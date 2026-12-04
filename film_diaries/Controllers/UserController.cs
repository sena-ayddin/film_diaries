using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using film_diaries.Models;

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

        // GET: User/MyList (My List)
        public ActionResult MyList()
        {
            return View();
        }

        // GET: User/WatchHistory (Watch History)
        public ActionResult WatchHistory()
        {
            return View();
        }

        // GET: User/Settings (Settings)
        public ActionResult Settings()
        {
            return View();
        }

        // GET: User/Subscription (Subscription Page)
        public ActionResult Subscription()
        {
            // Aylık Abonelik Ücreti
            var sampleSub = db.Subscriptions.FirstOrDefault();
            ViewBag.MonthlyPrice = sampleSub != null ? sampleSub.MonthlyFee : 99.90m;

            return View();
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