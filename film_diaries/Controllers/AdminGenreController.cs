using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web.Mvc;
using film_diaries.Models;

namespace film_diaries.Controllers
{
    // Tur ekle/sil formlari Content Management sayfasinin ustunde; bu controller sadece POST alir
    // ve islemden sonra Content Management sayfasina geri doner.
    [Authorize(Roles = "Admin")]
    public class AdminGenreController : Controller
    {
        private readonly FilmDiariesContext db = new FilmDiariesContext();
        private static readonly Regex NamePattern = new Regex(@"^[\p{L}\p{N}][\p{L}\p{N} \-']{1,39}$");

        // AJAX: yazarken tur onerileri (JSON)
        [HttpGet]
        public JsonResult Suggest(string term)
        {
            term = (term ?? "").Trim();
            var names = db.Set<Genre>()
                          .Where(g => term == "" || g.GenreName.Contains(term))
                          .OrderBy(g => g.GenreName)
                          .Select(g => g.GenreName)
                          .Take(10)
                          .ToList();
            return Json(names, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Add(string newGenreName)
        {
            string name = (newGenreName ?? "").Trim();
            if (!NamePattern.IsMatch(name))
            {
                TempData["Error"] = "Genre name must be 2-40 characters (letters, numbers, spaces, - or ').";
            }
            else if (db.Set<Genre>().Any(g => g.GenreName == name))
            {
                TempData["Error"] = "A genre named \"" + name + "\" already exists.";
            }
            else
            {
                db.Set<Genre>().Add(new Genre { GenreName = name, GenreDescription = name });
                db.SaveChanges();
                TempData["Success"] = "Genre \"" + name + "\" added.";
            }
            return RedirectToAction("Index", "AdminContent");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(string genreName)
        {
            string name = (genreName ?? "").Trim();
            var genre = db.Set<Genre>().FirstOrDefault(g => g.GenreName == name);
            if (genre == null)
            {
                TempData["Error"] = "No genre named \"" + name + "\" was found.";
                return RedirectToAction("Index", "AdminContent");
            }

            try
            {
                // Turu iceriklerden de cikar, sonra turu sil
                int id = genre.GenreID;
                db.Set<ContentGenre>().RemoveRange(db.Set<ContentGenre>().Where(cg => cg.GenreID == id));
                db.Set<Genre>().Remove(genre);
                db.SaveChanges();
                TempData["Success"] = "Genre \"" + name + "\" deleted.";
            }
            catch (DbUpdateException)
            {
                TempData["Error"] = "Genre \"" + name + "\" could not be deleted.";
            }
            return RedirectToAction("Index", "AdminContent");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}
