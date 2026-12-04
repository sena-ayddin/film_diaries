using System;
using System.Collections.Generic;
using System.Data.Entity.Infrastructure;
using System.Globalization;
using System.Linq;
using System.Web.Mvc;
using System.Web.Security;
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
        public ActionResult Edit([Bind(Include = "UserId,UserName,UserEmail,Role")] EditUserViewModel model)
        {
            long id = model.UserId;
            bool isAdmin = id < 0;
            int adminId = isAdmin ? (int)(-id) : 0;
            string role = model.Role == "Admin" ? "Admin" : "User";

            UserEntity user = null;
            Admin admin = null;
            if (isAdmin)
            {
                admin = db.Set<Admin>().Find(adminId);
                if (admin == null) return HttpNotFound();
            }
            else
            {
                user = db.Set<UserEntity>().Find(id);
                if (user == null) return HttpNotFound();
            }

            string email = (model.UserEmail ?? "").Trim();
            bool taken = db.Set<UserEntity>().Any(u => u.UserEmail == email && u.UserID != id)
                         || db.Set<Admin>().Any(a => a.AdminEmail == email && a.AdminID != adminId);
            if (taken) ModelState.AddModelError("UserEmail", "This email is already in use.");

            if (isAdmin && role == "User")
            {
                if (adminId == CurrentAdminId())
                    ModelState.AddModelError("Role", "You cannot remove your own admin role.");
                else if (db.Set<Admin>().Count() <= 1)
                    ModelState.AddModelError("Role", "There must be at least one admin.");
            }

            if (!ModelState.IsValid)
            {
                FillEditDetails(model);
                return View("Index", BuildIndex(null, null, model, null));
            }

            string name = model.UserName.Trim();

            if (!isAdmin && role == "User")
            {
                user.UserName = name;
                user.UserEmail = email;
                db.SaveChanges();

                TempData["Success"] = "User updated.";
                return RedirectToAction("Index", new { selected = id });
            }

            if (isAdmin && role == "Admin")
            {
                admin.AdminName = name;
                admin.AdminEmail = email;
                db.SaveChanges();

                TempData["Success"] = "Admin updated.";
                return RedirectToAction("Index", new { selected = id });
            }

            if (!isAdmin && role == "Admin")
            {
                var newAdmin = new Admin
                {
                    AdminName = name,
                    AdminEmail = email,
                    AdminPasswordHash = user.UserPasswordHash
                };
                db.Set<Admin>().Add(newAdmin);
                RemoveUserData(user.UserID);
                db.Set<UserEntity>().Remove(user);
                db.SaveChanges();

                TempData["Success"] = name + " is now an Admin.";
                return RedirectToAction("Index", new { selected = -(long)newAdmin.AdminID });
            }

            var newUser = new UserEntity
            {
                UserName = name,
                UserEmail = email,
                UserPasswordHash = admin.AdminPasswordHash,
                CreatedAt = DateTime.Now
            };
            db.Set<UserEntity>().Add(newUser);

            int me = CurrentAdminId();
            int heir = me > 0 ? me : db.Set<Admin>().Where(a => a.AdminID != adminId).Select(a => a.AdminID).First();
            foreach (var note in db.Set<Notification>().Where(x => x.AdminID == adminId).ToList())
                note.AdminID = heir;

            db.Set<Admin>().Remove(admin);
            db.SaveChanges();

            db.Set<WatchList>().Add(new WatchList { UserID = newUser.UserID });
            db.Set<WatchHistory>().Add(new WatchHistory { UserID = newUser.UserID });
            db.SaveChanges();

            TempData["Success"] = name + " is now a User.";
            return RedirectToAction("Index", new { selected = newUser.UserID });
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
                ? "Admin added."
                : "User added.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(long userId)
        {
            if (userId < 0)
            {
                TempData["Error"] = "Admins cannot be deleted here. Change the role to User first.";
                return RedirectToAction("Index", new { selected = userId });
            }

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
            var admins = db.Set<Admin>().AsQueryable();

            if (!string.IsNullOrWhiteSpace(q))
            {
                string term = q.Trim();
                long number;
                if (long.TryParse(term, out number))
                {
                    users = users.Where(u => u.UserID.ToString().Contains(term) || u.UserName.Contains(term));
                    admins = admins.Where(a => a.AdminID.ToString().Contains(term) || a.AdminName.Contains(term));
                }
                else
                {
                    users = users.Where(u => u.UserName.Contains(term));
                    admins = admins.Where(a => a.AdminName.Contains(term));
                }
            }

            var list = users.OrderBy(u => u.UserID).Take(200)
                            .Select(u => new { u.UserID, u.UserName }).ToList();
            var ids = list.Select(x => x.UserID).ToList();

            var subs = db.Set<Subscription>().Where(s => ids.Contains(s.UserID))
                         .Select(s => new { s.UserID, Start = (DateTime?)s.StartAt, End = (DateTime?)s.EndAt })
                         .ToList();
            var latest = subs.GroupBy(s => s.UserID)
                             .ToDictionary(g => g.Key, g => g.OrderByDescending(s => s.Start).First());

            var rows = list.Select(x => new UserRowViewModel
            {
                UserId = x.UserID,
                UserName = x.UserName,
                SubscriptionStart = latest.ContainsKey(x.UserID) ? latest[x.UserID].Start : null,
                SubscriptionEnd = latest.ContainsKey(x.UserID) ? latest[x.UserID].End : null
            }).ToList();

            var adminRows = admins.OrderBy(a => a.AdminID)
                                  .Select(a => new { a.AdminID, a.AdminName }).ToList()
                                  .Select(a => new UserRowViewModel
                                  {
                                      UserId = -(long)a.AdminID,
                                      UserName = a.AdminName,
                                      IsAdmin = true
                                  });
            rows.AddRange(adminRows);
            return rows;
        }

        private EditUserViewModel LoadEdit(long id)
        {
            if (id < 0)
            {
                var admin = db.Set<Admin>().Find((int)(-id));
                if (admin == null) return null;

                var avm = new EditUserViewModel
                {
                    UserId = id,
                    UserName = admin.AdminName,
                    UserEmail = admin.AdminEmail,
                    Role = "Admin"
                };
                FillEditDetails(avm);
                return avm;
            }

            var user = db.Set<UserEntity>().Find(id);
            if (user == null) return null;

            var vm = new EditUserViewModel
            {
                UserId = user.UserID,
                UserName = user.UserName,
                UserEmail = user.UserEmail,
                Role = "User"
            };
            FillEditDetails(vm);
            return vm;
        }

        private void FillEditDetails(EditUserViewModel vm)
        {
            long id = vm.UserId;

            if (id < 0)
            {
                vm.SubscriptionPlan = "None";
                vm.SubscriptionStatus = "None";
                vm.RentedContents = new List<RentedContentViewModel>();
                vm.RentedContentCount = 0;
                if (string.IsNullOrEmpty(vm.Role)) vm.Role = "Admin";
                return;
            }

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

        private void RemoveUserData(long userId)
        {
            var listIds = db.Set<WatchList>().Where(w => w.UserID == userId).Select(w => w.WatchListID).ToList();
            var historyIds = db.Set<WatchHistory>().Where(h => h.UserID == userId).Select(h => h.WatchHistoryID).ToList();

            db.Set<WatchListItem>().RemoveRange(db.Set<WatchListItem>().Where(i => listIds.Contains(i.WatchListID)));
            db.Set<WatchHistoryItem>().RemoveRange(db.Set<WatchHistoryItem>().Where(i => historyIds.Contains(i.WatchHistoryID)));
            db.Set<WatchList>().RemoveRange(db.Set<WatchList>().Where(w => w.UserID == userId));
            db.Set<WatchHistory>().RemoveRange(db.Set<WatchHistory>().Where(h => h.UserID == userId));
            db.Set<Purchase>().RemoveRange(db.Set<Purchase>().Where(p => p.UserID == userId));
            db.Set<Subscription>().RemoveRange(db.Set<Subscription>().Where(x => x.UserID == userId));
            db.Set<UserNotification>().RemoveRange(db.Set<UserNotification>().Where(n => n.UserID == userId));
        }

        private int CurrentAdminId()
        {
            var identity = User != null ? User.Identity as FormsIdentity : null;
            if (identity == null || identity.Ticket == null) return 0;

            string[] parts = (identity.Ticket.UserData ?? "").Split('|');
            int id;
            if (parts.Length == 2 && parts[0] == "Admin" && int.TryParse(parts[1], out id))
                return id;
            return 0;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}