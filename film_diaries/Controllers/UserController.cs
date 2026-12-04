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

        // ---------- Kayitli kartlar (Veritabanindaki SavedCard tablosundan) ----------
        private List<SavedCard> ReadCards(long uid)
        {
            return db.UserCards
                     .Where(c => c.UserID == uid)
                     .OrderBy(c => c.CardID)
                     .ToList()
                     .Select(c => new SavedCard { Bank = c.Bank, Last4 = c.Last4 })
                     .ToList();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AddCard(string bank, string cardNumber, string month, string year, string cvv, string phone)
        {
            long uid = AuthHelper.CurrentUserId(User);

            bank = (bank ?? "").Replace("|", " ").Replace(";", " ").Trim();
            string digits = new string((cardNumber ?? "").Where(char.IsDigit).ToArray());
            string cvvDigits = new string((cvv ?? "").Where(char.IsDigit).ToArray());

            int currentCount = db.UserCards.Count(c => c.UserID == uid);

            if (bank.Length == 0 || bank.Length > 40)
                TempData["Error"] = "Please enter the bank name.";
            else if (digits.Length != 16)
                TempData["Error"] = "Card number must have 16 digits.";
            else if (string.IsNullOrEmpty(month) || string.IsNullOrEmpty(year))
                TempData["Error"] = "Please choose the expiration date.";
            else if (cvvDigits.Length != 3)
                TempData["Error"] = "CVV must have 3 digits.";
            else if (currentCount >= 3)
                TempData["Error"] = "You can save up to 3 cards. Remove one first.";
            else
            {
                db.UserCards.Add(new UserCard
                {
                    UserID = uid,
                    Bank = bank,
                    Last4 = digits.Substring(12, 4),
                    Expiry = month.PadLeft(2, '0') + "/" + (year.Length >= 2 ? year.Substring(year.Length - 2) : year),
                    AddedAt = DateTime.Now
                });
                db.SaveChanges();
                TempData["Message"] = "Card added.";
            }
            return RedirectToAction("Subscription");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult RemoveCard(int index)
        {
            long uid = AuthHelper.CurrentUserId(User);
            var cards = db.UserCards.Where(c => c.UserID == uid).OrderBy(c => c.CardID).ToList();
            if (index >= 0 && index < cards.Count)
            {
                db.UserCards.Remove(cards[index]);
                db.SaveChanges();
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

        // Tek seferlik satin alma: once odeme sayfasina gider
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult BuyContent(long id)
        {
            return RedirectToAction("Checkout", new { type = "content", id = id });
        }

        // Aylik abonelik: once odeme sayfasina gider
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SubscribeNow(long? returnId)
        {
            return RedirectToAction("Checkout", new { type = "subscription", id = returnId });
        }

        // ---------- Odeme sayfasi (simule edilir, kart bilgisi saklanmaz) ----------
        [HttpGet]
        public ActionResult Checkout(string type, long? id)
        {
            var vm = BuildCheckout(type, id);
            if (vm == null) return HttpNotFound();
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Checkout(string type, long? id, string cardName, string cardNumber, string month, string year, string cvv)
        {
            long uid = AuthHelper.CurrentUserId(User);
            if (uid == 0) return RedirectToAction("Login", "Account");

            var vm = BuildCheckout(type, id);
            if (vm == null) return HttpNotFound();

            string digits = new string((cardNumber ?? "").Where(char.IsDigit).ToArray());
            string cvvDigits = new string((cvv ?? "").Where(char.IsDigit).ToArray());
            int m = 0, y = 0;
            bool dateOk = int.TryParse(month, out m) && int.TryParse(year, out y) && m >= 1 && m <= 12
                          && (y > DateTime.Now.Year || (y == DateTime.Now.Year && m >= DateTime.Now.Month));

            string error = null;
            if (string.IsNullOrWhiteSpace(cardName)) error = "Please enter the name on the card.";
            else if (digits.Length != 16) error = "Card number must have 16 digits.";
            else if (!dateOk) error = "Please choose a valid expiration date.";
            else if (cvvDigits.Length != 3) error = "CVV must have 3 digits.";

            if (error != null)
            {
                ViewBag.Error = error;
                ViewBag.CardName = cardName;
                return View(vm);
            }

            // Odeme basarili sayilir; kart bilgisi hicbir yere kaydedilmez.
            string last4 = digits.Substring(12, 4);
            if (!db.UserCards.Any(c => c.UserID == uid && c.Last4 == last4) && db.UserCards.Count(c => c.UserID == uid) < 3)
            {
                db.UserCards.Add(new UserCard
                {
                    UserID = uid,
                    Bank = "Saved Card",
                    Last4 = last4,
                    Expiry = m.ToString("00") + "/" + (y % 100).ToString("00"),
                    AddedAt = DateTime.Now
                });
                db.SaveChanges();
            }

            if (vm.Type == "content")
            {
                if (!db.Purchases.Any(p => p.UserID == uid && p.ContentID == vm.ContentId.Value))
                {
                    db.Purchases.Add(new Purchase
                    {
                        UserID = uid,
                        ContentID = vm.ContentId.Value,
                        PurchaseDate = DateTime.Now,
                        PurchasePrice = vm.Amount
                    });
                    db.SaveChanges();
                }
                TempData["Message"] = "Payment successful. Enjoy watching!";
                return RedirectToAction("Details", "Home", new { id = vm.ContentId.Value });
            }

            bool active = db.Subscriptions.Any(s => s.UserID == uid && s.Status == "Active" && s.EndAt > DateTime.Now);
            if (!active)
            {
                db.Subscriptions.Add(new film_diaries.Models.Subscription
                {
                    UserID = uid,
                    StartAt = DateTime.Now,
                    EndAt = DateTime.Now.AddMonths(1),
                    CancelledAt = null,
                    MonthlyFee = vm.Amount,
                    Status = "Active"
                });
                db.SaveChanges();
            }
            TempData["Message"] = "Payment successful. Your subscription is active.";
            if (vm.ContentId.HasValue)
                return RedirectToAction("Details", "Home", new { id = vm.ContentId.Value });
            return RedirectToAction("Subscription");
        }

        private CheckoutViewModel BuildCheckout(string type, long? id)
        {
            if (type == "content" && id.HasValue)
            {
                var c = db.Contents.Find(id.Value);
                if (c == null) return null;
                return new CheckoutViewModel
                {
                    Type = "content",
                    ContentId = c.ContentID,
                    Title = c.ContentTitle,
                    PosterURL = c.PosterURL,
                    Description = "One-time purchase",
                    Amount = c.ContentPrice
                };
            }
            if (type == "subscription")
            {
                var sample = db.Subscriptions.FirstOrDefault();
                return new CheckoutViewModel
                {
                    Type = "subscription",
                    ContentId = id,
                    Title = "FilmDiaries Premium",
                    Description = "Monthly subscription, unlimited access to every title",
                    Amount = sample != null ? sample.MonthlyFee : 99.90m
                };
            }
            return null;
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