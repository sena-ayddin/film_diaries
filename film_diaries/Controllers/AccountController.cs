using System;
using System.Linq;
using System.Web.Mvc;
using film_diaries.Models;

namespace film_diaries.Controllers
{
    public class AccountController : Controller
    {
        private FilmDiariesContext db = new FilmDiariesContext();

        public ActionResult MyList()
        {
            return View();
        }

        public ActionResult Subscription()
        {
            // Aylık Abonelik Ücreti
            var sampleSub = db.Subscriptions.FirstOrDefault();
            ViewBag.MonthlyPrice = sampleSub != null ? sampleSub.MonthlyFee : 99.90m;

            return View();
        }

        [HttpGet]
        public ActionResult ForgotPassword()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ForgotPassword(string email)
        {
            if (!string.IsNullOrEmpty(email))
            {
                var user = db.Users.FirstOrDefault(u => u.UserEmail == email);
                if (user != null)
                {
                    var rng = new Random();
                    string randomPassword = rng.Next(100000, 999999).ToString();

                    // Replace this with your password hashing / reset-code logic
                    user.UserPasswordHash = randomPassword;

                    db.SaveChanges();
                }
            }

            return View();
        }

        [HttpGet]
        public ActionResult ForgotPasswordResetCode(string email, string resetCode)
        {
            if (!string.IsNullOrEmpty(email) && !string.IsNullOrEmpty(resetCode))
            {
                var user = db.Users.FirstOrDefault(u =>
                    u.UserEmail == email &&
                    u.UserPasswordHash != null &&
                    u.UserPasswordHash.Contains(resetCode));

                if (user != null)
                {
                    return View(user);
                }
            }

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