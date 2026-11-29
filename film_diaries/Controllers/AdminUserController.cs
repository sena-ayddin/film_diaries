using System;
using System.Collections.Generic;
using System.Data.Entity.Infrastructure;
using System.Globalization;
using System.Linq;
using System.Web.Mvc;
using film_diaries.Helpers;
using film_diaries.Models;
using film_diaries.ViewModels;
using ContentEntity = film_diaries.Models.Content;
using UserEntity = film_diaries.Models.User;

namespace film_diaries.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminUserController : Controller
    {
        private readonly FilmDiariesContext db = new FilmDiariesContext();

        // GET: AdminUser?q=ali&selected=5
        public ActionResult Index(string q = null, long? selected = null)
        {
            return View(BuildIndex(q, selected, null, null));
        }

        // AJAX: arama sonucu satirlari
        [HttpGet]
        public ActionResult Search(string q)
        {
            return PartialView("_UserRows", QueryUsers(q));
        }

        // AJAX: secilen kullanicinin duzenleme paneli
        [HttpGet]
        public ActionResult Details(long id)
        {
            var edit = LoadEdit(id);
            if (edit == null) return HttpNotFound();
            return PartialView("_EditUser", edit);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "UserId,UserName,UserEmail")] EditUserViewModel model)
        {
            var user = db.Set<UserEntity>().Find(model.UserId);
            if (user == null) return HttpNotFound();

            string email = (model.UserEmail ?? "").Trim();
            long id = model.UserId;
            bool taken = db.Set<UserEntity>().Any(u => u.UserEmail == email && u.UserID != id)
                         || db.Set<Admin>().Any(a => a.AdminEmail == email);
            if (taken) ModelState.AddModelError("UserEmail", "This email is already in use.");

            if (!ModelState.IsValid)
            {
                FillEditDetails(model);
                return View("Index", BuildIndex(null, null, model, null));
            }

            user.UserName = model.UserName.Trim();
            user.UserEmail = email;
            db.SaveChanges();

            TempData["Success"] = "User updated.";
            return RedirectToAction("Index", new { selected = model.UserId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Add([Bind(Prefix = "Add")] AddUserViewModel model)
        {
            if (model == null) return RedirectToAction("Index");

            string email = (model.Email ?? "").Trim();
            bool taken = db.Set<UserEntity>().Any(u => u.UserEmail == email)
                         || db.Set<Admin>().Any(a => a.AdminEmail == email);
            if (taken) ModelState.AddModelError("Add.Email", "This email is already in use.");

            if (!ModelState.IsValid)
            {
                model.Password = null;
                return View("Index", BuildIndex(null, null, null, model));
            }

            string hash = PasswordHasher.Hash(model.Password);
            string name = model.FullName.Trim();

            if (model.Role == "Admin")
            {
                db.Set<Admin>().Add(new Admin { AdminName = name, AdminEmail = email, AdminPasswordHash = hash });
            }
            else
            {
                db.Set<UserEntity>().Add(new UserEntity
                {
                    UserName = name,
                    UserEmail = email,
                    UserPasswordHash = hash,
                    CreatedAt = DateTime.Now
                });
            }
            db.SaveChanges();

            TempData["Success"] = model.Role == "Admin"
                ? "Admin added. Admins are not listed here."
                : "User added.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(long userId)
        {
            var user = db.Set<UserEntity>().Find(userId);
            if (user == null) return HttpNotFound();

            try
            {
                db.Set<Purchase>().RemoveRange(db.Set<Purchase>().Where(p => p.UserID == userId));
                db.Set<Subscription>().RemoveRange(db.Set<Subscription>().Where(s => s.UserID == userId));
                db.Set<UserNotification>().RemoveRange(db.Set<UserNotification>().Where(n => n.UserID == userId));
                db.Set<UserEntity>().Remove(user);
                db.SaveChanges();
            }
            catch (DbUpdateException)
            {
                TempData["Error"] = "This user still has linked records (watch list or history), so it could not be deleted.";
                return RedirectToAction("Index", new { selected = userId });
            }

            TempData["Success"] = "User deleted.";
            return RedirectToAction("Index");
        }

        // ---------- yardimcilar ----------

        private AdminUserIndexViewModel BuildIndex(string q, long? selected, EditUserViewModel edit, AddUserViewModel add)
        {
            var vm = new AdminUserIndexViewModel
            {
                Query = q,
                Users = QueryUsers(q),
                Add = add ?? new AddUserViewModel { Role = "User" }
            };
            vm.Edit = edit ?? (selected.HasValue ? LoadEdit(selected.Value) : null);
            return vm;
        }

        private List<UserRowViewModel> QueryUsers(string q)
        {
            var users = db.Set<UserEntity>().AsQueryable();

            if (!string.IsNullOrWhiteSpace(q))
            {
                q = q.Trim();
                long id;
                if (long.TryParse(q, out id))
                    users = users.Where(u => u.UserID == id || u.UserName.Contains(q));
                else
                    users = users.Where(u => u.UserName.Contains(q));
            }

            var list = users.OrderBy(u => u.UserID).Take(200)
                            .Select(u => new { u.UserID, u.UserName }).ToList();
            var ids = list.Select(x => x.UserID).ToList();

            var subs = db.Set<Subscription>().Where(s => ids.Contains(s.UserID))
                         .Select(s => new { s.UserID, Start = (DateTime?)s.StartAt, End = (DateTime?)s.EndAt })
                         .ToList();
            var latest = subs.GroupBy(s => s.UserID)
                             .ToDictionary(g => g.Key, g => g.OrderByDescending(s => s.Start).First());

            return list.Select(x => new UserRowViewModel
            {
                UserId = x.UserID,
                UserName = x.UserName,
                SubscriptionStart = latest.ContainsKey(x.UserID) ? latest[x.UserID].Start : null,
                SubscriptionEnd = latest.ContainsKey(x.UserID) ? latest[x.UserID].End : null
            }).ToList();
        }

        private EditUserViewModel LoadEdit(long id)
        {
            var user = db.Set<UserEntity>().Find(id);
            if (user == null) return null;

            var vm = new EditUserViewModel
            {
                UserId = user.UserID,
                UserName = user.UserName,
                UserEmail = user.UserEmail
            };
            FillEditDetails(vm);
            return vm;
        }

        private void FillEditDetails(EditUserViewModel vm)
        {
            long id = vm.UserId;

            var sub = db.Set<Subscription>().Where(s => s.UserID == id)
                        .Select(s => new { Start = (DateTime?)s.StartAt, End = (DateTime?)s.EndAt, Fee = (decimal?)s.MonthlyFee, s.Status })
                        .OrderByDescending(s => s.Start)
                        .FirstOrDefault();

            vm.SubscriptionPlan = sub == null || sub.Fee == null
                ? "None"
                : "Monthly - " + sub.Fee.Value.ToString("N2", CultureInfo.InvariantCulture);
            vm.SubscriptionStart = sub == null ? null : sub.Start;
            vm.SubscriptionEnd = sub == null ? null : sub.End;
            vm.SubscriptionStatus = sub == null ? "None" : sub.Status;
            vm.Role = "User";

            vm.RentedContents = (from p in db.Set<Purchase>()
                                 where p.UserID == id
                                 join c in db.Set<ContentEntity>() on p.ContentID equals c.ContentID
                                 select new RentedContentViewModel
                                 {
                                     ContentId = c.ContentID,
                                     Title = c.ContentTitle,
                                     PosterUrl = c.PosterURL
                                 }).Distinct().ToList();
            vm.RentedContentCount = vm.RentedContents.Count;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}
