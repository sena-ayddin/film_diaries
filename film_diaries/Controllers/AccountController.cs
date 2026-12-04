using System;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using film_diaries.Helpers;
using film_diaries.Models;
using film_diaries.ViewModels;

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
            var sampleSub = db.Subscriptions.FirstOrDefault();
            ViewBag.MonthlyPrice = sampleSub != null ? sampleSub.MonthlyFee : 99.90m;

            return View();
        }

        [AllowAnonymous]
        public ActionResult Login(string returnUrl)
        {
            LoadTopContents();
            if (Request.IsAuthenticated)
            {
                if (string.IsNullOrEmpty(returnUrl))
                    return RedirectToAction("Index", "Home");

                ViewBag.Error = "You do not have permission to view this page. Please sign in with another account.";
            }

            ViewBag.ReturnUrl = returnUrl;
            return View(new LoginViewModel());
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public ActionResult Login(LoginViewModel model, string returnUrl)
        {
            LoadTopContents();
            ViewBag.ReturnUrl = returnUrl;

            if (!ModelState.IsValid)
                return View(model);

            string email = model.Email.Trim();

            var user = db.Users.FirstOrDefault(u => u.UserEmail == email);
            if (user != null && PasswordHasher.Verify(model.Password, user.UserPasswordHash))
            {
                SignIn(user.UserName, "User", user.UserID, model.RememberMe);
                Session["UserID"] = user.UserID;

                if (Url.IsLocalUrl(returnUrl))
                    return Redirect(returnUrl);
                return RedirectToAction("Index", "Home");
            }

            var admin = db.Admins.FirstOrDefault(a => a.AdminEmail == email);
            if (admin != null && PasswordHasher.Verify(model.Password, admin.AdminPasswordHash))
            {
                SignIn(admin.AdminName, "Admin", admin.AdminID, model.RememberMe);
                Session["AdminID"] = admin.AdminID;

                if (Url.IsLocalUrl(returnUrl))
                    return Redirect(returnUrl);
                return RedirectToAction("Index", "AdminDashboard");
            }

            ModelState.AddModelError("", "Invalid email or password.");
            return View(model);
        }

        [AllowAnonymous]
        public ActionResult Register()
        {
            if (Request.IsAuthenticated)
                return RedirectToAction("Index", "Home");

            return View(new RegisterViewModel());
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public ActionResult Register(RegisterViewModel model)
        {
            if (!string.IsNullOrEmpty(model.Email))
            {
                string email = model.Email.Trim();
                if (db.Users.Any(u => u.UserEmail == email) || db.Admins.Any(a => a.AdminEmail == email))
                    ModelState.AddModelError("Email", "This email is already registered.");
            }

            if (!ModelState.IsValid)
                return View(model);

            var user = new User
            {
                UserName = model.UserName.Trim(),
                UserEmail = model.Email.Trim(),
                UserPasswordHash = PasswordHasher.Hash(model.Password),
                CreatedAt = DateTime.Now
            };
            db.Users.Add(user);
            db.SaveChanges();

            db.WatchLists.Add(new WatchList { UserID = user.UserID });
            db.WatchHistories.Add(new WatchHistory { UserID = user.UserID });
            db.SaveChanges();

            SignIn(user.UserName, "User", user.UserID, false);
            Session["UserID"] = user.UserID;

            return RedirectToAction("Index", "Home");
        }

        // Login sayfasinin arka planindaki "en cok izlenenler" afisleri
        private void LoadTopContents()
        {
            var topIds = db.WatchHistoryItems
                           .GroupBy(w => w.ContentID)
                           .OrderByDescending(g => g.Count())
                           .Select(g => g.Key)
                           .Take(12)
                           .ToList();

            var list = db.Contents
                         .Where(c => topIds.Contains(c.ContentID) && c.PosterURL != null && c.PosterURL != "")
                         .ToList()
                         .OrderBy(c => topIds.IndexOf(c.ContentID))
                         .ToList();

            if (list.Count < 12)
            {
                int need = 12 - list.Count;
                var more = db.Contents
                             .Where(c => c.PosterURL != null && c.PosterURL != "" && !topIds.Contains(c.ContentID))
                             .OrderByDescending(c => c.ContentReleaseDate)
                             .Take(need)
                             .ToList();
                list.AddRange(more);
            }

            ViewBag.TopContents = list;
        }

        public ActionResult Logout()
        {
            FormsAuthentication.SignOut();
            Session.Clear();
            Session.Abandon();
            return RedirectToAction("Index", "Home");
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

        private void SignIn(string name, string role, long id, bool rememberMe)
        {
            var ticket = new FormsAuthenticationTicket(
                1,
                name,
                DateTime.Now,
                DateTime.Now.AddMinutes(60),
                rememberMe,
                role + "|" + id);

            var cookie = new HttpCookie(FormsAuthentication.FormsCookieName, FormsAuthentication.Encrypt(ticket));
            cookie.HttpOnly = true;
            if (rememberMe)
                cookie.Expires = ticket.Expiration;

            Response.Cookies.Add(cookie);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                db.Dispose();
            base.Dispose(disposing);
        }
    }
}