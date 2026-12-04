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

     
        public ActionResult Index(string q = null, long? selected = null)
        {
            return View(BuildIndex(q, selected, null, null));
        }

        
        [HttpGet]
        public ActionResult Search(string q)
        {
            return PartialView("_UserRows", QueryUsers(q));
        }

        
        [HttpGet]
        public ActionResult Details(long id)
        {
            var edit = LoadEdit(id);
            if (edit == null) return HttpNotFound();
            return PartialView("_EditUser", edit);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "UserId,UserName,UserEmail,Role")] EditUserViewModel model)
        {
            var user = db.Set<UserEntity>().Find(model.UserId);
            if (user == null) return HttpNotFound();

            long id = model.UserId;
            string email = (model.UserEmail ?? "").Trim();
            string role = model.Role == "Admin" ? "Admin" : "User";

            bool taken = db.Set<UserEntity>().Any(u => u.UserEmail == email && u.UserID != id);
            if (taken) ModelState.AddModelError("UserEmail", "This email is already in use.");

            if (user.Role == "Admin" && role == "User")
            {
                if (id == AuthHelper.CurrentUserId(User))
                    ModelState.AddModelError("Role", "You cannot remove your own admin role.");
                else if (db.Set<UserEntity>().Count(u => u.Role == "Admin") <= 1)
                    ModelState.AddModelError("Role", "There must be at least one admin.");
            }

            if (!ModelState.IsValid)
            {
                FillEditDetails(model);
                return View("Index", BuildIndex(null, null, model, null));
            }

            user.UserName = model.UserName.Trim();
            user.UserEmail = email;
            user.Role = role;
            db.SaveChanges();

            TempData["Success"] = "User updated.";
            return RedirectToAction("Index", new { selected = id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Add([Bind(Prefix = "Add")] AddUserViewModel model)
        {
            if (model == null) return RedirectToAction("Index");

            string email = (model.Email ?? "").Trim();
            bool taken = db.Set<UserEntity>().Any(u => u.UserEmail == email);
            if (taken) ModelState.AddModelError("Add.Email", "This email is already in use.");

            if (!ModelState.IsValid)
            {
                model.Password = null;
                return View("Index", BuildIndex(null, null, null, model));
            }

            string hash = PasswordHasher.Hash(model.Password);
            string name = model.FullName.Trim();

            var newUser = new UserEntity
            {
                UserName = name,
                UserEmail = email,
                UserPasswordHash = hash,
                Role = model.Role == "Admin" ? "Admin" : "User",
                CreatedAt = DateTime.Now
            };
            db.Set<UserEntity>().Add(newUser);
            db.SaveChanges();

            db.Set<WatchList>().Add(new WatchList { UserID = newUser.UserID });
            db.Set<WatchHistory>().Add(new WatchHistory { UserID = newUser.UserID });
            db.SaveChanges();

            TempData["Success"] = model.Role == "Admin"
                ? "Admin added."
                : "User added.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(long userId)
        {
            var user = db.Set<UserEntity>().Find(userId);
            if (user == null) return HttpNotFound();

            if (userId == AuthHelper.CurrentUserId(User))
            {
                TempData["Error"] = "You cannot delete your own account.";
                return RedirectToAction("Index", new { selected = userId });
            }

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
                string term = q.Trim();
                long number;
                if (long.TryParse(term, out number))
                    users = users.Where(u => u.UserID.ToString().Contains(term) || u.UserName.Contains(term));
                else
                    users = users.Where(u => u.UserName.Contains(term));
            }

            var list = users.OrderBy(u => u.UserID).Take(200)
                            .Select(u => new { u.UserID, u.UserName, u.Role }).ToList();
            var ids = list.Select(x => x.UserID).ToList();

            var subs = db.Set<Subscription>().Where(s => ids.Contains(s.UserID))
                         .Select(s => new { s.UserID, Start = (DateTime?)s.StartAt, End = (DateTime?)s.EndAt })
                         .ToList();
            var latest = subs.GroupBy(s => s.UserID)
                             .ToDictionary(g => g.Key, g => g.OrderByDescending(s => s.Start).First());

            var adminNumbers = AdminNumbers();

            return list.Select(x => new UserRowViewModel
            {
                UserId = x.UserID,
                UserName = x.UserName,
                IsAdmin = x.Role == "Admin",
                DisplayId = DisplayIdFor(x.UserID, x.Role, adminNumbers),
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
                UserEmail = user.UserEmail,
                Role = user.Role == "Admin" ? "Admin" : "User"
            };
            FillEditDetails(vm);
            return vm;
        }

        private void FillEditDetails(EditUserViewModel vm)
        {
            long id = vm.UserId;
            var dbUser = db.Set<UserEntity>().Find(id);
            vm.DisplayId = DisplayIdFor(id, dbUser != null ? dbUser.Role : "User", AdminNumbers());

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
            if (string.IsNullOrEmpty(vm.Role)) vm.Role = "User";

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

        
        private Dictionary<long, int> AdminNumbers()
        {
            var adminIds = db.Set<UserEntity>().Where(u => u.Role == "Admin")
                             .OrderBy(u => u.UserID).Select(u => u.UserID).ToList();
            var numbers = new Dictionary<long, int>();
            for (int i = 0; i < adminIds.Count; i++)
                numbers[adminIds[i]] = i + 1;
            return numbers;
        }

        private static string DisplayIdFor(long userId, string role, Dictionary<long, int> adminNumbers)
        {
            if (role == "Admin" && adminNumbers.ContainsKey(userId))
                return "A" + adminNumbers[userId];
            return userId.ToString();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}