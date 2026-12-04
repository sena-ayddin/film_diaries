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