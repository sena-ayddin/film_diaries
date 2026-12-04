using film_diaries.Models;
using System.Linq;
using System.Web.Mvc;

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
        public ActionResult ForgotPassword(string email)
        {
            if (!string.IsNullOrEmpty(email))
            {
                var user = db.Users.FirstOrDefault(u => u.UserEmail == email);
                if (user != null)
                {
                    // Create a temporary password and assign to the user
                    string randomPassword = System.Web.Security.Random.Shared();

                    // In real application, you would use your own method like PasswordHasher here
                    db.Users.Update(user);
                    db.SaveChanges();
                }
            }

            return View();
        }

        [HttpPost]
        public ActionResult ForgotPassword(string email)
        {
            if (!string.IsNullOrEmpty(email))
            {
                var user = db.Users.FirstOrDefault(u => u.UserEmail == email);
                if (user != null)
                {
                    // Create a temporary password and assign to the user
                    string randomPassword = System.Web.Security.Random.Shared();

                    // In real application, you would use your own method like PasswordHasher here
                    db.Users.Update(user);
                    db.SaveChanges();
                }
            }

            return View();
        }

        public ActionResult ForgotPasswordResetCode(string resetCode)
        {
            if (!string.IsNullOrEmpty(resetCode))
            {
                var user = db.Users.FirstOrDefault(u => u.UserEmail == email && u.UserPasswordHash.Contains(resetCode));
                if (user != null)
                {
                    return View(user);
                }
            }

            return View();
        }
    }
}
