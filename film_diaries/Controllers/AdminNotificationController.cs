using System;
using System.Collections.Generic;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Web.Mvc;
using film_diaries.Models;
using film_diaries.ViewModels;
using NotificationEntity = film_diaries.Models.Notification;
using UserEntity = film_diaries.Models.User;

namespace film_diaries.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminNotificationController : Controller
    {
        private readonly FilmDiariesContext db = new FilmDiariesContext();

        public ActionResult Index(string q = null, int? selected = null)
        {
            return View(BuildIndex(q, selected, null, null));
        }

        [HttpGet]
        public ActionResult Search(string q)
        {
            return PartialView("_NotificationRows", QueryRows(q));
        }

        [HttpGet]
        public ActionResult Details(int id)
        {
            var vm = LoadEdit(id);
            if (vm == null) return HttpNotFound();
            return PartialView("_EditNotification", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "NotificationId,Title,Message,SendAt,Audience,AdminName")] NotificationFormViewModel model)
        {
            var n = db.Set<NotificationEntity>().Find(model.NotificationId);
            if (n == null) return HttpNotFound();

            Admin admin = FindAdmin(model.AdminName, "");
            if (!ModelState.IsValid)
                return View("Index", BuildIndex(null, null, model, null));

            n.Title = model.Title.Trim();
            n.Message = model.Message.Trim();
            n.SendAt = model.SendAt.Value;
            n.Audience = model.Audience;
            n.AdminID = admin.AdminID;
            db.SaveChanges();
            SyncRecipients(n.NotificationID, n.Audience);

            TempData["Success"] = "Notification updated.";
            return RedirectToAction("Index", new { selected = n.NotificationID });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Add([Bind(Prefix = "Add")] NotificationFormViewModel model)
        {
            if (model == null) return RedirectToAction("Index");

            Admin admin = FindAdmin(model.AdminName, "Add.");
            if (!ModelState.IsValid)
                return View("Index", BuildIndex(null, null, null, model));

            var n = new NotificationEntity
            {
                Title = model.Title.Trim(),
                Message = model.Message.Trim(),
                SendAt = model.SendAt.Value,
                Audience = model.Audience,
                AdminID = admin.AdminID
            };
            db.Set<NotificationEntity>().Add(n);
            db.SaveChanges();
            SyncRecipients(n.NotificationID, n.Audience);

            TempData["Success"] = "Notification added.";
            return RedirectToAction("Index", new { selected = n.NotificationID });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int notificationId)
        {
            var n = db.Set<NotificationEntity>().Find(notificationId);
            if (n == null) return HttpNotFound();

            try
            {
                db.Set<UserNotification>().RemoveRange(db.Set<UserNotification>().Where(un => un.NotificationID == notificationId));
                db.Set<NotificationEntity>().Remove(n);
                db.SaveChanges();
            }
            catch (DbUpdateException)
            {
                TempData["Error"] = "This notification could not be deleted.";
                return RedirectToAction("Index", new { selected = notificationId });
            }

            TempData["Success"] = "Notification deleted.";
            return RedirectToAction("Index");
        }

        // ---------- yardimcilar ----------

        // Admin adini Admin tablosunda arar; bulunamazsa forma hata ekler
        private Admin FindAdmin(string name, string prefix)
        {
            string n = (name ?? "").Trim();
            Admin admin = db.Set<Admin>().FirstOrDefault(a => a.AdminName == n);
            if (admin == null && !string.IsNullOrEmpty(n))
                ModelState.AddModelError(prefix + "AdminName", "No admin with this name was found.");
            return admin;
        }

        // Bildirimi hedef kitledeki kullanicilara dagitir (UserNotification kayitlari)
        private void SyncRecipients(int notificationId, string audience)
        {
            List<long> target;
            if (audience == "Subscribed")
                target = db.Set<Subscription>().Where(s => s.Status == "Active").Select(s => s.UserID).Distinct().ToList();
            else
                target = db.Set<UserEntity>().Select(u => u.UserID).ToList();

            var existing = db.Set<UserNotification>().Where(un => un.NotificationID == notificationId).ToList();
            db.Set<UserNotification>().RemoveRange(existing.Where(e => !target.Contains(e.UserID)).ToList());

            var have = new HashSet<long>(existing.Select(e => e.UserID));
            foreach (long uid in target.Where(u => !have.Contains(u)))
                db.Set<UserNotification>().Add(new UserNotification { NotificationID = notificationId, UserID = uid, IsRead = false });
            db.SaveChanges();
        }

        private string CurrentAdminName()
        {
            if (User == null || User.Identity == null || !User.Identity.IsAuthenticated) return "";
            string id = User.Identity.Name;
            var a = db.Set<Admin>().FirstOrDefault(x => x.AdminName == id || x.AdminEmail == id);
            return a != null ? a.AdminName : "";
        }

        private AdminNotificationIndexViewModel BuildIndex(string q, int? selected, NotificationFormViewModel edit, NotificationFormViewModel add)
        {
            var vm = new AdminNotificationIndexViewModel
            {
                Query = q,
                Rows = QueryRows(q),
                Add = add ?? new NotificationFormViewModel
                {
                    Audience = "General",
                    SendAt = DateTime.Now,
                    AdminName = CurrentAdminName()
                }
            };
            vm.Edit = edit ?? (selected.HasValue ? LoadEdit(selected.Value) : null);
            return vm;
        }

        private List<NotificationRowViewModel> QueryRows(string q)
        {
            var rows = from n in db.Set<NotificationEntity>()
                       join a in db.Set<Admin>() on n.AdminID equals a.AdminID
                       select new { n.NotificationID, n.Title, n.SendAt, n.Audience, a.AdminName };

            if (!string.IsNullOrWhiteSpace(q))
            {
                q = q.Trim();
                int id;
                if (int.TryParse(q, out id))
                    rows = rows.Where(r => r.NotificationID == id || r.Title.Contains(q) || r.AdminName.Contains(q));
                else
                    rows = rows.Where(r => r.Title.Contains(q) || r.AdminName.Contains(q));
            }

            return rows.OrderByDescending(r => r.SendAt).Take(200).ToList()
                       .Select(r => new NotificationRowViewModel
                       {
                           NotificationId = r.NotificationID,
                           Title = r.Title,
                           SendAt = r.SendAt,
                           Audience = r.Audience,
                           AdminName = r.AdminName
                       }).ToList();
        }

        private NotificationFormViewModel LoadEdit(int id)
        {
            var row = (from n in db.Set<NotificationEntity>()
                       where n.NotificationID == id
                       join a in db.Set<Admin>() on n.AdminID equals a.AdminID
                       select new { n.NotificationID, n.Title, n.Message, n.SendAt, n.Audience, a.AdminName }).FirstOrDefault();
            if (row == null) return null;

            return new NotificationFormViewModel
            {
                NotificationId = row.NotificationID,
                Title = row.Title,
                Message = row.Message,
                SendAt = row.SendAt,
                Audience = row.Audience,
                AdminName = row.AdminName
            };
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}
