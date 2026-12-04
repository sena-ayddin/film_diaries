using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using film_diaries.Models;
using System.Net;
using film_diaries.Helpers;

namespace film_diaries.Controllers
{
    public class HomeController : Controller
    {
        private FilmDiariesContext db = new FilmDiariesContext();

        // 1. Ana Sayfa (Home/Index)
        public ActionResult Index()
        {
            Random rng = new Random();

            var allContents = db.Contents
                                .OrderByDescending(c => c.ContentReleaseDate)
                                .ToList();

            // Sponsor (Öne Çıkan) Film ve Türleri
            var sponsorMovie = allContents.FirstOrDefault(c => c.ContentTitle == "10 Things I Hate About You")
                               ?? allContents.FirstOrDefault(c => c.ContentAccessType == "Rent")
                               ?? allContents.FirstOrDefault();
            ViewBag.SponsorMovie = sponsorMovie;

            if (sponsorMovie != null)
            {
                var genreIds = db.ContentGenres
                                 .Where(cg => cg.ContentID == sponsorMovie.ContentID)
                                 .Select(cg => cg.GenreID)
                                 .ToList();
                var genreNames = db.Genres
                                   .Where(g => genreIds.Contains(g.GenreID))
                                   .Select(g => g.GenreName)
                                   .ToList();
                ViewBag.SponsorGenres = string.Join("/", genreNames);
            }

            // Aylık Abonelik Ücreti
            var sampleSub = db.Subscriptions.FirstOrDefault();
            ViewBag.MonthlyPrice = sampleSub != null ? sampleSub.MonthlyFee : 99.90m;

            // Kullanıcı giriş yapmış mı kontrolü
            bool isLoggedIn = User.Identity.IsAuthenticated || Session["UserID"] != null;
            ViewBag.IsLoggedIn = isLoggedIn;

            if (isLoggedIn)  
            {
                // "We are still right where you left us..." (İzlemeye Devam Et)
                List<Content> continueWatching = new List<Content>();
                long? currentUserId = Session["UserID"] != null ? (long?)Convert.ToInt64(Session["UserID"]) : null;

                if (currentUserId != null)
                {
                    var history = db.WatchHistories.FirstOrDefault(wh => wh.UserID == currentUserId);
                    if (history != null)
                    {
                        var continueIds = db.WatchHistoryItems
                                            .Where(whi => whi.WatchHistoryID == history.WatchHistoryID && !whi.Completed)
                                            .OrderByDescending(whi => whi.LastWatchedAt)
                                            .Select(whi => whi.ContentID)
                                            .ToList();
                        continueWatching = allContents.Where(c => continueIds.Contains(c.ContentID)).ToList();
                    }
                }

                // "Just for you" (Sizin İçin)
                ViewBag.ContinueWatching = continueWatching;
                ViewBag.JustForYou = allContents.Take(9).ToList();

                // "Since you liked [X]..." (Benzer İçerikler)
                Content referenceContent = null;
                if (currentUserId != null)
                {
                    var userWatchList = db.WatchLists.FirstOrDefault(wl => wl.UserID == currentUserId);
                    if (userWatchList != null)
                    {
                        var lastLikedId = db.WatchListItems
                                            .Where(wli => wli.WatchListID == userWatchList.WatchListID)
                                            .OrderByDescending(wli => wli.AddedAt)
                                            .Select(wli => wli.ContentID)
                                            .FirstOrDefault();
                        referenceContent = allContents.FirstOrDefault(c => c.ContentID == lastLikedId);
                    }

                    if (referenceContent == null)
                    {
                        var lastWatchedId = continueWatching.Select(c => c.ContentID).FirstOrDefault();
                        referenceContent = allContents.FirstOrDefault(c => c.ContentID == lastWatchedId);
                    }
                }
                referenceContent = referenceContent ?? allContents.Skip(1).FirstOrDefault() ?? allContents.FirstOrDefault();
                ViewBag.ReferenceContent = referenceContent;

                if (referenceContent != null)
                {
                    var refGenreIds = db.ContentGenres
                                        .Where(cg => cg.ContentID == referenceContent.ContentID)
                                        .Select(cg => cg.GenreID)
                                        .ToList();

                    var similarContentIds = db.ContentGenres
                                              .Where(cg => refGenreIds.Contains(cg.GenreID) && cg.ContentID != referenceContent.ContentID)
                                              .Select(cg => cg.ContentID)
                                              .Distinct()
                                              .ToList();

                    ViewBag.SimilarContents = allContents.Where(c => similarContentIds.Contains(c.ContentID)).Take(8).ToList();
                }
            }
            else
            {
                // Giriş yapmamış ziyaretçiler için genel vitrin listesi
                ViewBag.NewReleases = allContents.Take(9).OrderBy(x => rng.Next()).ToList();
            }

            // "Top Rated" (Herkes için görünür)
            var topPurchasedIds = db.Purchases
                                    .GroupBy(p => p.ContentID)
                                    .OrderByDescending(g => g.Count())
                                    .Select(g => g.Key)
                                    .Take(6)
                                    .ToList();

            var topRated = allContents.Where(c => topPurchasedIds.Contains(c.ContentID))
                                    .OrderBy(x => rng.Next())
                                    .Take(3)
                                    .ToList();
            ViewBag.TopRated = topRated.Any() ? topRated : allContents.OrderBy(x => rng.Next()).Take(3).ToList();

            ViewBag.Genres = db.Genres.OrderBy(g => g.GenreName).ToList();
            ViewBag.ContentGenres = db.ContentGenres.ToList();

            var shuffledContents = allContents.OrderBy(x => rng.Next()).ToList();

            return View(shuffledContents);
        }

        // 2. İçerik Sayfası (Home/Details/5)
        public ActionResult Details(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            var content = db.Contents.Find(id);
            if (content == null)
            {
                return HttpNotFound();
            }

            // İçeriğin türlerini çekme
            var genreIds = db.ContentGenres
                             .Where(cg => cg.ContentID == id)
                             .Select(cg => cg.GenreID)
                             .ToList();
            ViewBag.Genres = db.Genres.Where(g => genreIds.Contains(g.GenreID)).ToList();

            // Dizi ise sezon ve bölümlerini çekme
            if (content.ContentType == "Series")
            {
                ViewBag.Episodes = db.Episodes
                                     .Where(e => e.ContentID == id)
                                     .OrderBy(e => e.SeasonNumber)
                                     .ThenBy(e => e.EpisodeNumber)
                                     .ToList();
            }
            // --- Details sayfasi icin ek veriler ---
            long uid = AuthHelper.CurrentUserId(User);
            ViewBag.IsUser = uid != 0;

            var sampleSub = db.Subscriptions.FirstOrDefault();
            ViewBag.MonthlyPrice = sampleSub != null ? sampleSub.MonthlyFee : 99.90m;

            bool inList = false;
            bool hasAccess = content.ContentAccessType == "Free";
            bool canContinue = false;

            if (uid != 0)
            {
                var list = db.WatchLists.FirstOrDefault(w => w.UserID == uid);
                if (list != null)
                    inList = db.WatchListItems.Any(i => i.WatchListID == list.WatchListID && i.ContentID == id);

                if (content.ContentType != "Series" && db.Purchases.Any(p => p.UserID == uid && p.ContentID == id))
                    hasAccess = true;

                if ((content.ContentAccessType == "Subscription" || content.ContentType == "Series") &&
                    db.Subscriptions.Any(s => s.UserID == uid && s.Status == "Active" && s.EndAt > DateTime.Now))
                    hasAccess = true;

                var watchHistory = db.WatchHistories.FirstOrDefault(wh => wh.UserID == uid);
                if (watchHistory != null)
                {
                    canContinue = db.WatchHistoryItems.Any(whi =>
                        whi.WatchHistoryID == watchHistory.WatchHistoryID &&
                        whi.ContentID == id &&
                        !whi.Completed);
                }
            }

            ViewBag.InWatchList = inList;
            ViewBag.HasAccess = hasAccess;
            ViewBag.PlayLabel = canContinue ? "Play from where you left" : "Play";

            var sameGenreContentIds = db.ContentGenres
                                        .Where(cg => genreIds.Contains(cg.GenreID) && cg.ContentID != id)
                                        .Select(cg => cg.ContentID)
                                        .Distinct()
                                        .ToList();
            ViewBag.Recommended = db.Contents
                                    .Where(c => sameGenreContentIds.Contains(c.ContentID))
                                    .OrderByDescending(c => c.ContentReleaseDate)
                                    .Take(6)
                                    .ToList();
            // İçerik bazlı YouTube URL (isteğe göre ContentID ile özelleştirebilirsin)
            string title = (content.ContentTitle ?? "").Trim();
            ViewBag.WatchUrl = "https://www.youtube.com/results?search_query=" + Uri.EscapeDataString(title + " official trailer");

            return View(content);
        }

        // 3. Arama Sayfası (Home/Search?query=...)
        public ActionResult Search(string query)
        {
            ViewBag.SearchQuery = query;

            if (string.IsNullOrWhiteSpace(query))
            {
                return View(new List<Content>());
            }

            var results = db.Contents
                            .Where(c => c.ContentTitle.Contains(query) ||
                                        c.ContentDescription.Contains(query) ||
                                        c.StudioName.Contains(query))
                            .OrderByDescending(c => c.ContentReleaseDate)
                            .ToList();

            return View(results);
        }

        // AJAX Canlı Arama (jQuery $.ajax isteği için JSON döndürür)
        [HttpGet]
        public JsonResult LiveSearch(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                return Json(new List<object>(), JsonRequestBehavior.AllowGet);
            }

            var results = db.Contents
                            .Where(c => c.ContentTitle.Contains(query))
                            .OrderBy(c => c.ContentTitle)
                            .Take(6)
                            .Select(c => new
                            {
                                id = c.ContentID,
                                title = c.ContentTitle,
                                type = c.ContentType,
                                year = c.ContentReleaseDate.Year,
                                poster = c.PosterURL
                            })
                            .ToList();

            return Json(results, JsonRequestBehavior.AllowGet);
        }

        // 4. Hakkımızda (Home/About)
        public ActionResult About()
        {
            return View();
        }

        // 5. İletişim (Home/Contact)
        public ActionResult Contact()
        {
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
