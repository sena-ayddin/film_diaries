using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using film_diaries.Models;
using film_diaries.Helpers;
using film_diaries.ViewModels;

namespace film_diaries.Controllers
{
    [Authorize]
    public class UserController : Controller
    {
        private FilmDiariesContext db = new FilmDiariesContext();

        // GET: User/Profile (My Profile)
        public ActionResult MyProfile()
        {
            return View();
        }

        // ---------- My List ----------
        public ActionResult MyList()
        {
            long uid = AuthHelper.CurrentUserId(User);
            var list = db.WatchLists.FirstOrDefault(w => w.UserID == uid);

            var contents = new List<Content>();
            if (list != null)
            {
                var ids = db.WatchListItems
                            .Where(i => i.WatchListID == list.WatchListID)
                            .OrderByDescending(i => i.AddedAt)
                            .Select(i => i.ContentID)
                            .ToList();

                var found = db.Contents.Where(c => ids.Contains(c.ContentID)).ToList();
                contents = ids.Select(id => found.FirstOrDefault(c => c.ContentID == id))
                              .Where(c => c != null).ToList();
            }
            return View(contents);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult RemoveFromList(long id)
        {
            long uid = AuthHelper.CurrentUserId(User);
            var list = db.WatchLists.FirstOrDefault(w => w.UserID == uid);
            if (list != null)
            {
                var item = db.WatchListItems.FirstOrDefault(i => i.WatchListID == list.WatchListID && i.ContentID == id);
                if (item != null)
                {
                    db.WatchListItems.Remove(item);
                    db.SaveChanges();
                }
            }
            return RedirectToAction("MyList");
        }

        // ---------- Watch History ----------
        public ActionResult WatchHistory()
        {
            long uid = AuthHelper.CurrentUserId(User);
            var history = db.WatchHistories.FirstOrDefault(h => h.UserID == uid);

            var rows = new List<HistoryRow>();
            if (history != null)
            {
                var items = db.WatchHistoryItems
                              .Where(i => i.WatchHistoryID == history.WatchHistoryID)
                              .OrderByDescending(i => i.LastWatchedAt)
                              .ToList();
                var ids = items.Select(i => i.ContentID).ToList();
                var contents = db.Contents.Where(c => ids.Contains(c.ContentID)).ToList();

                foreach (var it in items)
                {
                    var c = contents.FirstOrDefault(x => x.ContentID == it.ContentID);
                    if (c == null) continue;
                    int pct = it.Completed ? 100
                            : (c.ContentDuration > 0 ? (int)Math.Min(100, it.StoppedAt * 100 / c.ContentDuration) : 0);
                    rows.Add(new HistoryRow { Content = c, Completed = it.Completed, Percent = pct, LastWatchedAt = it.LastWatchedAt });
                }
            }

            bool subscribed = db.Subscriptions.Any(s => s.UserID == uid && s.Status == "Active" && s.EndAt > DateTime.Now);
            var notifications = db.Notifications
                                  .Where(n => n.Audience == "General" || n.Audience == "LoggedIn" || (subscribed && n.Audience == "Subscribed"))
                                  .OrderByDescending(n => n.SendAt)
                                  .Take(4)
                                  .ToList();

            var watchedIds = rows.Select(r => r.Content.ContentID).ToList();
            var recommended = db.Contents
                                .Where(c => !watchedIds.Contains(c.ContentID) && c.PosterURL != null && c.PosterURL != "")
                                .OrderByDescending(c => c.ContentReleaseDate)
                                .Take(3)
                                .ToList();

            return View(new WatchHistoryPageViewModel { Rows = rows, Notifications = notifications, Recommended = recommended });
        }

        // ---------- Settings (Profile) ----------
        public ActionResult Settings()
        {
            long uid = AuthHelper.CurrentUserId(User);
            var user = db.Users.Find(uid);
            if (user == null) return RedirectToAction("Login", "Account");

            var langCookie = Request.Cookies["fd_lang_" + uid];
            ViewBag.Language = langCookie != null && !string.IsNullOrEmpty(langCookie.Value) ? langCookie.Value : "English";
            return View(user);
        }

        // Dil tercihi (cerezde tutulur, veritabanina yazilmaz)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SavePreferences(string language)
        {
            long uid = AuthHelper.CurrentUserId(User);
            if (language != "English" && language != "Turkish") language = "English";

            var cookie = new HttpCookie("fd_lang_" + uid, language) { Expires = DateTime.Now.AddDays(365), HttpOnly = true };
            Response.Cookies.Set(cookie);

            TempData["Message"] = "Your language preference has been saved.";
            return RedirectToAction("Settings");
        }

        // ---------- Security ----------
        public ActionResult Security()
        {
            var user = db.Users.Find(AuthHelper.CurrentUserId(User));
            if (user == null) return RedirectToAction("Login", "Account");
            return View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateName(string userName)
        {
            var user = db.Users.Find(AuthHelper.CurrentUserId(User));
            if (user == null) return RedirectToAction("Login", "Account");

            userName = (userName ?? "").Trim();
            if (userName.Length < 3 || userName.Length > 100)
            {
                TempData["Error"] = "Username must be between 3 and 100 characters.";
                return RedirectToAction("Settings");
            }

            user.UserName = userName;
            db.SaveChanges();
            TempData["Message"] = "Your profile has been updated.";
            return RedirectToAction("Settings");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateEmail(string email)
        {
            var user = db.Users.Find(AuthHelper.CurrentUserId(User));
            if (user == null) return RedirectToAction("Login", "Account");

            email = (email ?? "").Trim();
            if (email.Length == 0 || email.Length > 150 || !email.Contains("@"))
                TempData["Error"] = "Please enter a valid email address.";
            else if (db.Users.Any(u => u.UserEmail == email && u.UserID != user.UserID))
                TempData["Error"] = "This email is already registered.";
            else
            {
                user.UserEmail = email;
                db.SaveChanges();
                TempData["Message"] = "Your email has been updated.";
            }
            return RedirectToAction("Security");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ChangePassword(string currentPassword, string newPassword, string confirmPassword)
        {
            var user = db.Users.Find(AuthHelper.CurrentUserId(User));
            if (user == null) return RedirectToAction("Login", "Account");

            if (!PasswordHasher.Verify(currentPassword ?? "", user.UserPasswordHash))
                TempData["Error"] = "Current password is incorrect.";
            else if (string.IsNullOrEmpty(newPassword) || newPassword.Length < 4)
                TempData["Error"] = "New password must be at least 4 characters.";
            else if (newPassword != confirmPassword)
                TempData["Error"] = "New passwords do not match.";
            else
            {
                user.UserPasswordHash = PasswordHasher.Hash(newPassword);
                db.SaveChanges();
                TempData["Message"] = "Your password has been changed.";
            }
            return RedirectToAction("Security");
        }

        // ---------- Subscription ----------
        public ActionResult Subscription()
        {
            long uid = AuthHelper.CurrentUserId(User);

            var active = db.Subscriptions
                           .Where(s => s.UserID == uid && s.Status == "Active" && s.EndAt > DateTime.Now)
                           .OrderByDescending(s => s.StartAt)
                           .FirstOrDefault();
            var sample = db.Subscriptions.FirstOrDefault();

            var purchases = db.Purchases.Where(p => p.UserID == uid).OrderByDescending(p => p.PurchaseDate).ToList();
            var pIds = purchases.Select(p => p.ContentID).ToList();
            var pContents = db.Contents.Where(c => pIds.Contains(c.ContentID)).ToList();

            var rows = new List<PurchaseRow>();
            foreach (var p in purchases)
            {
                var c = pContents.FirstOrDefault(x => x.ContentID == p.ContentID);
                if (c != null)
                    rows.Add(new PurchaseRow { Content = c, PurchaseDate = p.PurchaseDate, Price = p.PurchasePrice });
            }

            var posters = db.Contents
                            .Where(c => c.PosterURL != null && c.PosterURL != "")
                            .OrderByDescending(c => c.ContentReleaseDate)
                            .Take(3)
                            .ToList();

            return View(new SubscriptionPageViewModel
            {
                Cards = ReadCards(uid),
                Active = active,
                Posters = posters,
                Purchases = rows,
                MonthlyFee = active != null ? active.MonthlyFee : (sample != null ? sample.MonthlyFee : 99.90m)
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CancelSubscription()
        {
            long uid = AuthHelper.CurrentUserId(User);
            var subs = db.Subscriptions.Where(s => s.UserID == uid && s.Status == "Active").ToList();
            foreach (var s in subs)
            {
                s.Status = "Cancelled";
                s.CancelledAt = DateTime.Now;
            }
            db.SaveChanges();
            TempData["Message"] = "Your subscription has been cancelled.";
            return RedirectToAction("Subscription");
        }

        // ---------- Kayitli kartlar (sadece banka adi + son 4 hane, cerezde) ----------
        private List<SavedCard> ReadCards(long uid)
        {
            var list = new List<SavedCard>();
            var cookie = Request.Cookies["fd_cards_" + uid];
            if (cookie == null || string.IsNullOrEmpty(cookie.Value)) return list;

            foreach (var part in HttpUtility.UrlDecode(cookie.Value).Split(';'))
            {
                var bits = part.Split('|');
                if (bits.Length == 2 && bits[1].Length == 4)
                    list.Add(new SavedCard { Bank = bits[0], Last4 = bits[1] });
            }
            return list;
        }

        private void WriteCards(long uid, List<SavedCard> cards)
        {
            string raw = string.Join(";", cards.Select(c => c.Bank + "|" + c.Last4));
            var cookie = new HttpCookie("fd_cards_" + uid, HttpUtility.UrlEncode(raw))
            {
                Expires = DateTime.Now.AddDays(30),
                HttpOnly = true
            };
            Response.Cookies.Set(cookie);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AddCard(string bank, string cardNumber, string month, string year, string cvv, string phone)
        {
            long uid = AuthHelper.CurrentUserId(User);

            bank = (bank ?? "").Replace("|", " ").Replace(";", " ").Trim();
            string digits = new string((cardNumber ?? "").Where(char.IsDigit).ToArray());
            string cvvDigits = new string((cvv ?? "").Where(char.IsDigit).ToArray());

            var cards = ReadCards(uid);

            if (bank.Length == 0 || bank.Length > 40)
                TempData["Error"] = "Please enter the bank name.";
            else if (digits.Length != 16)
                TempData["Error"] = "Card number must have 16 digits.";
            else if (string.IsNullOrEmpty(month) || string.IsNullOrEmpty(year))
                TempData["Error"] = "Please choose the expiration date.";
            else if (cvvDigits.Length != 3)
                TempData["Error"] = "CVV must have 3 digits.";
            else if (cards.Count >= 3)
                TempData["Error"] = "You can save up to 3 cards. Remove one first.";
            else
            {
                // Sadece son 4 hane saklanir; kart numarasinin tamami, CVV ve telefon kaydedilmez.
                cards.Add(new SavedCard { Bank = bank, Last4 = digits.Substring(12, 4) });
                WriteCards(uid, cards);
                TempData["Message"] = "Card added.";
            }
            return RedirectToAction("Subscription");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult RemoveCard(int index)
        {
            long uid = AuthHelper.CurrentUserId(User);
            var cards = ReadCards(uid);
            if (index >= 0 && index < cards.Count)
            {
                cards.RemoveAt(index);
                WriteCards(uid, cards);
                TempData["Message"] = "Card removed.";
            }
            return RedirectToAction("Subscription");
        }

        // Detay sayfasindaki "Add to My List" butonu (ekle / cikar)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ToggleWatchList(long id)
        {
            long uid = film_diaries.Helpers.AuthHelper.CurrentUserId(User);
            if (uid == 0) return RedirectToAction("Login", "Account");

            var list = db.WatchLists.FirstOrDefault(w => w.UserID == uid);
            if (list == null)
            {
                list = new WatchList { UserID = uid };
                db.WatchLists.Add(list);
                db.SaveChanges();
            }

            var item = db.WatchListItems.FirstOrDefault(i => i.WatchListID == list.WatchListID && i.ContentID == id);
            if (item == null)
                db.WatchListItems.Add(new WatchListItem { WatchListID = list.WatchListID, ContentID = id, AddedAt = DateTime.Now });
            else
                db.WatchListItems.Remove(item);
            db.SaveChanges();

            return RedirectToAction("Details", "Home", new { id = id });
        }

        // Tek seferlik satin alma (odeme simule edilir, gercek kart bilgisi alinmaz)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult BuyContent(long id)
        {
            long uid = film_diaries.Helpers.AuthHelper.CurrentUserId(User);
            if (uid == 0) return RedirectToAction("Login", "Account");

            var content = db.Contents.Find(id);
            if (content == null) return HttpNotFound();

            if (!db.Purchases.Any(p => p.UserID == uid && p.ContentID == id))
            {
                db.Purchases.Add(new Purchase
                {
                    UserID = uid,
                    ContentID = id,
                    PurchaseDate = DateTime.Now,
                    PurchasePrice = content.ContentPrice
                });
                db.SaveChanges();
            }

            TempData["Message"] = "Purchase completed. Enjoy watching!";
            return RedirectToAction("Details", "Home", new { id = id });
        }

        // Aylik abonelik baslatma (odeme simule edilir)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SubscribeNow(long? returnId)
        {
            long uid = film_diaries.Helpers.AuthHelper.CurrentUserId(User);
            if (uid == 0) return RedirectToAction("Login", "Account");

            bool active = db.Subscriptions.Any(s => s.UserID == uid && s.Status == "Active" && s.EndAt > DateTime.Now);
            if (!active)
            {
                var sample = db.Subscriptions.FirstOrDefault();
                decimal fee = sample != null ? sample.MonthlyFee : 99.90m;

                db.Subscriptions.Add(new film_diaries.Models.Subscription
                {
                    UserID = uid,
                    StartAt = DateTime.Now,
                    EndAt = DateTime.Now.AddMonths(1),
                    CancelledAt = null,
                    MonthlyFee = fee,
                    Status = "Active"
                });
                db.SaveChanges();
            }

            TempData["Message"] = "Your subscription is active. Enjoy unlimited watching!";
            if (returnId.HasValue)
                return RedirectToAction("Details", "Home", new { id = returnId.Value });
            return RedirectToAction("Subscription");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}