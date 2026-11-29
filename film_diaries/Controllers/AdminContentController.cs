using System;
using System.Collections.Generic;
using System.Data.Entity.Infrastructure;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using film_diaries.Models;
using film_diaries.ViewModels;
using ContentEntity = film_diaries.Models.Content;

namespace film_diaries.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminContentController : Controller
    {
        private readonly FilmDiariesContext db = new FilmDiariesContext();

        private static readonly string[] PosterExtensions = { ".jpg", ".jpeg", ".png", ".webp" };
        private const int MaxPosterBytes = 2 * 1024 * 1024;
        private const string PosterFolder = "~/Content/images/posters/";

        public ActionResult Index(string q = null, long? selected = null)
        {
            return View(BuildIndex(q, selected, null, null));
        }

        [HttpGet]
        public ActionResult Search(string q)
        {
            return PartialView("_ContentRows", QueryContents(q));
        }

        [HttpGet]
        public ActionResult Details(long id)
        {
            var vm = LoadEdit(id);
            if (vm == null) return HttpNotFound();
            return PartialView("_EditContent", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "ContentId,ContentName,StudioName,ReleaseDate,ContentType,Price,VideoUrl,EpisodeStructure,SelectedGenreIds,PosterFile")] ContentFormViewModel model)
        {
            var content = db.Set<ContentEntity>().Find(model.ContentId);
            if (content == null) return HttpNotFound();

            decimal price;
            ValidateExtras(model, "", out price);

            if (!ModelState.IsValid)
            {
                model.CurrentPosterUrl = content.PosterURL;
                FillOptions(model);
                return View("Index", BuildIndex(null, null, model, null));
            }

            string oldPoster = content.PosterURL;
            string newPoster = HasFile(model.PosterFile) ? SavePoster(model.PosterFile) : null;

            Apply(content, model, price, newPoster);
            db.SaveChanges();
            SyncGenres(content.ContentID, model.SelectedGenreIds);
            SyncEpisodes(content.ContentID, model.ContentType, model.EpisodeStructure);

            if (newPoster != null) DeletePoster(oldPoster);

            TempData["Success"] = "Content updated.";
            return RedirectToAction("Index", new { selected = content.ContentID });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Add([Bind(Prefix = "Add")] ContentFormViewModel model)
        {
            if (model == null) return RedirectToAction("Index");

            decimal price;
            ValidateExtras(model, "Add.", out price);

            if (!ModelState.IsValid)
            {
                FillOptions(model);
                return View("Index", BuildIndex(null, null, null, model));
            }

            var content = new ContentEntity
            {
                // Tasarimda olmayan, ama veritabaninda bulunan alanlar icin varsayilanlar
                ContentDuration = 0,
                ContentDescription = "",
                ContentAccessType = "Rent",
                PosterURL = ""
            };
            string poster = HasFile(model.PosterFile) ? SavePoster(model.PosterFile) : null;
            Apply(content, model, price, poster);

            db.Set<ContentEntity>().Add(content);
            db.SaveChanges();
            SyncGenres(content.ContentID, model.SelectedGenreIds);
            SyncEpisodes(content.ContentID, model.ContentType, model.EpisodeStructure);

            TempData["Success"] = "Content added.";
            return RedirectToAction("Index", new { selected = content.ContentID });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(long contentId)
        {
            var content = db.Set<ContentEntity>().Find(contentId);
            if (content == null) return HttpNotFound();

            if (db.Set<Purchase>().Any(p => p.ContentID == contentId))
            {
                TempData["Error"] = "This content has been rented or bought by users, so it cannot be deleted.";
                return RedirectToAction("Index", new { selected = contentId });
            }

            string poster = content.PosterURL;
            try
            {
                db.Set<ContentGenre>().RemoveRange(db.Set<ContentGenre>().Where(g => g.ContentID == contentId));
                db.Set<Episode>().RemoveRange(db.Set<Episode>().Where(e => e.ContentID == contentId));
                db.Set<ContentEntity>().Remove(content);
                db.SaveChanges();
            }
            catch (DbUpdateException)
            {
                TempData["Error"] = "This content is still linked to watch lists or history, so it could not be deleted.";
                return RedirectToAction("Index", new { selected = contentId });
            }

            DeletePoster(poster);
            TempData["Success"] = "Content deleted.";
            return RedirectToAction("Index");
        }

        // ---------- dogrulama ----------

        private void ValidateExtras(ContentFormViewModel m, string prefix, out decimal price)
        {
            price = 0m;

            if (m.SelectedGenreIds == null || m.SelectedGenreIds.Count == 0)
                ModelState.AddModelError(prefix + "SelectedGenreIds", "Pick at least one genre.");

            if (!string.IsNullOrWhiteSpace(m.Price) &&
                !decimal.TryParse(m.Price.Trim().Replace(',', '.'), NumberStyles.Number, CultureInfo.InvariantCulture, out price))
                ModelState.AddModelError(prefix + "Price", "Enter a valid price, e.g. 49.90.");

            if (m.ContentType == "Series")
            {
                if (ParseStructure(m.EpisodeStructure) == null)
                    ModelState.AddModelError(prefix + "EpisodeStructure", "Add at least one season with at least one episode.");
            }

            if (HasFile(m.PosterFile))
            {
                string ext = Path.GetExtension(m.PosterFile.FileName ?? "").ToLowerInvariant();
                if (!PosterExtensions.Contains(ext))
                    ModelState.AddModelError(prefix + "PosterFile", "Poster must be a .jpg, .png or .webp image.");
                else if (m.PosterFile.ContentLength > MaxPosterBytes)
                    ModelState.AddModelError(prefix + "PosterFile", "Poster must be smaller than 2 MB.");
            }
        }

        // "5,7,3" -> [5,7,3]; gecersizse veya bossa null
        private static List<int> ParseStructure(string s)
        {
            if (string.IsNullOrWhiteSpace(s)) return null;
            var result = new List<int>();
            foreach (string part in s.Split(','))
            {
                int n;
                if (!int.TryParse(part, out n) || n < 1 || n > 99) return null;
                result.Add(n);
            }
            return result.Count > 0 && result.Count <= 30 ? result : null;
        }

        // ---------- veri islemleri ----------

        private void Apply(ContentEntity c, ContentFormViewModel m, decimal price, string newPosterUrl)
        {
            c.ContentTitle = m.ContentName.Trim();
            c.StudioName = m.StudioName.Trim();
            c.ContentReleaseDate = m.ReleaseDate.Value;
            c.ContentType = m.ContentType;
            c.ContentPrice = price;
            c.MediaURL = m.VideoUrl.Trim();
            if (newPosterUrl != null) c.PosterURL = newPosterUrl;
        }

        private void SyncGenres(long contentId, List<int> selected)
        {
            var valid = db.Set<Genre>().Select(g => g.GenreID).ToList();
            var ids = (selected ?? new List<int>()).Distinct().Where(i => valid.Contains(i)).ToList();

            var existing = db.Set<ContentGenre>().Where(g => g.ContentID == contentId).ToList();
            db.Set<ContentGenre>().RemoveRange(existing.Where(e => !ids.Contains(e.GenreID)).ToList());
            foreach (int gid in ids.Where(i => !existing.Any(e => e.GenreID == i)))
                db.Set<ContentGenre>().Add(new ContentGenre { ContentID = contentId, GenreID = gid });
            db.SaveChanges();
        }

        private void SyncEpisodes(long contentId, string contentType, string structure)
        {
            // Once eskileri sil ve kaydet, sonra yenilerini ekle (ayni anahtar cakismasin diye)
            db.Set<Episode>().RemoveRange(db.Set<Episode>().Where(e => e.ContentID == contentId).ToList());
            db.SaveChanges();

            if (contentType != "Series") return;
            var counts = ParseStructure(structure);
            if (counts == null) return;

            for (int s = 0; s < counts.Count; s++)
                for (int e = 1; e <= counts[s]; e++)
                    db.Set<Episode>().Add(new Episode { ContentID = contentId, SeasonNumber = s + 1, EpisodeNumber = e });
            db.SaveChanges();
        }

        // ---------- poster dosyasi ----------

        private static bool HasFile(HttpPostedFileBase f)
        {
            return f != null && f.ContentLength > 0;
        }

        private string SavePoster(HttpPostedFileBase file)
        {
            string ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            string dir = Server.MapPath(PosterFolder);
            Directory.CreateDirectory(dir);
            string name = Guid.NewGuid().ToString("N") + ext;
            file.SaveAs(Path.Combine(dir, name));
            return PosterFolder + name;
        }

        private void DeletePoster(string url)
        {
            // Sadece bizim yukledigimiz posterleri sil (seed'deki hazir resimlere dokunma)
            if (string.IsNullOrEmpty(url) || !url.StartsWith(PosterFolder)) return;
            string path = Server.MapPath(url);
            if (System.IO.File.Exists(path)) System.IO.File.Delete(path);
        }

        // ---------- yardimcilar ----------

        private AdminContentIndexViewModel BuildIndex(string q, long? selected, ContentFormViewModel edit, ContentFormViewModel add)
        {
            if (add == null)
            {
                add = new ContentFormViewModel { ContentType = "Movie" };
                FillOptions(add);
            }
            var vm = new AdminContentIndexViewModel { Query = q, Rows = QueryContents(q), Add = add };
            vm.Edit = edit ?? (selected.HasValue ? LoadEdit(selected.Value) : null);
            return vm;
        }

        private List<ContentRowViewModel> QueryContents(string q)
        {
            var items = db.Set<ContentEntity>().AsQueryable();
            if (!string.IsNullOrWhiteSpace(q))
            {
                q = q.Trim();
                long id;
                if (long.TryParse(q, out id))
                    items = items.Where(c => c.ContentID == id || c.ContentTitle.Contains(q));
                else
                    items = items.Where(c => c.ContentTitle.Contains(q));
            }
            return items.OrderBy(c => c.ContentID).Take(200)
                        .Select(c => new ContentRowViewModel
                        {
                            ContentId = c.ContentID,
                            Name = c.ContentTitle,
                            ReleaseDate = c.ContentReleaseDate,
                            ContentType = c.ContentType
                        }).ToList();
        }

        private ContentFormViewModel LoadEdit(long id)
        {
            var c = db.Set<ContentEntity>().Find(id);
            if (c == null) return null;

            var vm = new ContentFormViewModel
            {
                ContentId = c.ContentID,
                ContentName = c.ContentTitle,
                StudioName = c.StudioName,
                ReleaseDate = c.ContentReleaseDate,
                ContentType = c.ContentType,
                Price = c.ContentPrice.ToString("0.00", CultureInfo.InvariantCulture),
                VideoUrl = c.MediaURL,
                CurrentPosterUrl = c.PosterURL,
                SelectedGenreIds = db.Set<ContentGenre>().Where(g => g.ContentID == id).Select(g => g.GenreID).ToList()
            };

            var episodes = db.Set<Episode>().Where(e => e.ContentID == id)
                             .Select(e => new { e.SeasonNumber, e.EpisodeNumber }).ToList();
            vm.EpisodeStructure = string.Join(",", episodes.GroupBy(e => e.SeasonNumber)
                                                           .OrderBy(g => g.Key).Select(g => g.Count()));
            FillOptions(vm);
            return vm;
        }

        private void FillOptions(ContentFormViewModel vm)
        {
            vm.AllGenres = db.Set<Genre>().OrderBy(g => g.GenreID)
                             .Select(g => new GenreOptionViewModel { Id = g.GenreID, Name = g.GenreName }).ToList();
            if (vm.SelectedGenreIds == null) vm.SelectedGenreIds = new List<int>();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}
