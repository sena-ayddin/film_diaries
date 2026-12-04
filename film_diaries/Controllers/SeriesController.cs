using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using film_diaries.Models;

namespace film_diaries.Controllers
{
    public class SeriesController : Controller
    {
        // GET: Series/Index
        [HttpGet]
        public ActionResult Index(string filter = null)
        {
            var seriesList = GetSeriesFromDatabase(filter);
            ViewBag.Filter = string.IsNullOrEmpty(filter) ? "All" : filter;
            return View(seriesList);
        }

        private List<Content> GetSeriesFromDatabase(string filter)
        {
            using (var db = new FilmDiariesContext())
            {
                var query = db.Contents
                    .Where(c => c.ContentType != null && c.ContentType.Trim().ToLower() == "series");

                if (!string.IsNullOrWhiteSpace(filter))
                {
                    var filterLower = filter.Trim().ToLower();
                    if (filterLower != "all")
                    {
                        string keyword = filterLower;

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
                            (c.ContentDescription != null && c.ContentDescription.ToLower().Contains(keyword)) ||
                            (c.ContentTitle != null && c.ContentTitle.ToLower().Contains(keyword)));
                    }
                }

                return query
                    .OrderByDescending(c => c.ContentReleaseDate)
                    .ToList();
            }
        }
    }
}