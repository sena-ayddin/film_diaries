using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Web.Mvc;

namespace film_diaries.Controllers
{
    public class MoviesController : Controller
    {
        // GET: Movies/Index
        [HttpGet]
        public ActionResult Index()
        {
            var movies = GetMoviesFromDatabase();
            ViewBag.Filter = "All";
            return View(movies);
        }

        [HttpGet]
        public ActionResult Index(string filter)
        {
            // Filters: All, Animation, Sci-Fi, Action
            var movies = GetMoviesFromDatabase(filter);
            ViewBag.Filter = filter ?? "All";
            return View(movies);
        }

        private List<Content> GetMoviesFromDatabase(string? filter)
        {
            using (var db = new FilmDiariesContext())
            {
                if (string.IsNullOrEmpty(filter))
                {
                    // Show only movies (Movie type)
                    return db.Contents
                        .Where(c => c.ContentType == "Movie")
                        .OrderByDescending(c => c.ContentReleaseDate)
                        .Take(100)
                        .ToList();
                }
                else
                {
                    var filterLower = filter.ToLower();
                    switch (filterLower)
                    {
                        case "animation":
                            return db.Contents
                                .Where(c => c.ContentType == "Movie" &&
                                        (c.ContentDescription?.Contains("Animation") >= 0 ||
                                         c.Genre.GenreName?.Contains("Animation") == true))
                                .OrderByDescending(c => c.ContentReleaseDate)
                                .Take(100)
                                .ToList();
                        case "scifi":
                        case "science fiction":
                            return db.Contents
                                .Where(c => c.ContentType == "Movie" &&
                                        (c.ContentDescription?.Contains("Science") >= 0 ||
                                         c.Genre.GenreName?.Contains("Science") >= 0))
                                .OrderByDescending(c => c.ContentReleaseDate)
                                .Take(100)
                                .ToList();
                        case "action":
                            return db.Contents
                                .Where(c => c.ContentType == "Movie" &&
                                        (c.Genre.GenreName?.Contains("Action") == true ||
                                         c.ContentDescription?.Contains("Action") >= 0))
                                .OrderByDescending(c => c.ContentReleaseDate)
                                .Take(100)
                                .ToList();
                        default:
                            return db.Contents
                                .Where(c => c.ContentType == "Movie")
                                .OrderByDescending(c => c.ContentReleaseDate)
                                .Take(100)
                                .ToList();
                    }
                }
            }
        }

        private List<Content> GetMoviesFromDatabase()
        {
            using (var db = new FilmDiariesContext())
            {
                return db.Contents
                    .Include(c => c.Genres)
                    .Where(c => c.ContentType == "Movie")
                    .OrderByDescending(c => c.ContentReleaseDate)
                    .Take(100)
                    .ToList();
            }
        }
    }
}
