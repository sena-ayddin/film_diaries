using System.Linq;
using System.Net;
using System.Web.Mvc;
using film_diaries.Models;

namespace film_diaries.Controllers
{
    public class SeriesController : Controller
    {
        private readonly FilmDiariesContext db = new FilmDiariesContext();

        // GET: Series?genreId=3
        public ActionResult Index(int? genreId)
        {
            var series = db.Contents.Where(c => c.ContentType == "Series");

            if (genreId.HasValue)
            {
                var idsInGenre = db.ContentGenres
                    .Where(cg => cg.GenreID == genreId.Value)
                    .Select(cg => cg.ContentID);

                series = series.Where(c => idsInGenre.Contains(c.ContentID));
            }

            ViewBag.Genres = db.Genres.OrderBy(g => g.GenreName).ToList();
            ViewBag.SelectedGenreId = genreId;

            return View(series.OrderBy(c => c.ContentTitle).ToList());
        }

        // GET: Series/Details/5
        public ActionResult Details(long? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var show = db.Contents
                .FirstOrDefault(c => c.ContentID == id && c.ContentType == "Series");

            if (show == null)
                return HttpNotFound();

            return View(show);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}