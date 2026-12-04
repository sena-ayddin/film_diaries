using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using film_diaries.Models;

namespace film_diaries.Controllers
{
    public class MoviesController : Controller
    {
        // GET: Movies/Index
        [HttpGet]
        public ActionResult Index(string filter = null)
        {
            // Filters: All, Animation, Sci-Fi, Action
            var movies = GetMoviesFromDatabase(filter);
            ViewBag.Filter = string.IsNullOrEmpty(filter) ? "All" : filter;
            return View(movies);
        }

        private List<Content> GetMoviesFromDatabase(string filter)
        {
            using (var db = new FilmDiariesContext())
            {
                var query = db.Contents
                    .Where(c => c.ContentType == "Movie");

                if (!string.IsNullOrWhiteSpace(filter))
                {
                    var filterLower = filter.Trim().ToLower();
                    string keyword = null;

                    switch (filterLower)
                    {
                        case "animation":
                            keyword = "animation";
                            break;
                        case "scifi":
                        case "science fiction":
                            keyword = "science";
                            break;
                        case "action":
                            keyword = "action";
                            break;
                        case "fantasy":
                            keyword = "fantasy";
                            break;
                        case "comedy":
                            keyword = "comedy";
                            break;
                    }

                    if (keyword != null)
                    {
                        var matchingGenreIds = db.Genres
                            .Where(g => g.GenreName != null && g.GenreName.ToLower().Contains(keyword))
                            .Select(g => g.GenreID)
                            .ToList();

                        var matchingContentIds = db.ContentGenres
                            .Where(cg => matchingGenreIds.Contains(cg.GenreID))
                            .Select(cg => cg.ContentID)
                            .ToList();

                        query = query.Where(c =>
                            matchingContentIds.Contains(c.ContentID) ||
                            (c.ContentDescription != null && c.ContentDescription.ToLower().Contains(keyword)));
                    }
                }

                return query
                    .OrderByDescending(c => c.ContentReleaseDate)
                    .Take(100)
                    .ToList();
            }
        }
    }
}