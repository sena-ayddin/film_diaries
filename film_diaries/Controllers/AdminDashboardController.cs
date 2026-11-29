using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web.Mvc;
using film_diaries.Models;
using film_diaries.ViewModels;
using UserEntity = film_diaries.Models.User;

namespace film_diaries.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminDashboardController : Controller
    {
        private readonly FilmDiariesContext db = new FilmDiariesContext();

        // Donut dilimleri ve chip'ler icin site paletinden turetilmis 16 renk
        private static readonly string[] Palette =
        {
            "#558121", "#812154", "#7FA84A", "#B5457F", "#3F6318", "#5E1A3E", "#A2C76B", "#D06A9B",
            "#5E7B52", "#FF3B8D", "#889388", "#C9D0C6", "#2F4A10", "#9A2E69", "#6C8F3A", "#E08FB4"
        };

        public ActionResult Index()
        {
            // "Active" degeri Subscription.Status icin varsayim; seed'deki gercek degere gore degistir.
            var activeSubs = db.Set<Subscription>().Where(s => s.Status == "Active");

            var vm = new AdminDashboardViewModel
            {
                AdminName = (User != null && User.Identity != null && User.Identity.IsAuthenticated)
                    ? User.Identity.Name : "Admin",
                TotalUsers = db.Set<UserEntity>().Count(),
                ActiveSubscribers = activeSubs.Select(s => s.UserID).Distinct().Count(),
                // "Rental" = Purchase kayitlari varsayimi
                RentalIncome = db.Set<Purchase>().Sum(p => (decimal?)p.PurchasePrice) ?? 0m,
                SubscriptionIncome = activeSubs.Sum(s => (decimal?)s.MonthlyFee) ?? 0m
            };

            // Tur basina kiralama sayisi: Purchase -> ContentGenre -> Genre
            var counts = (from p in db.Set<Purchase>()
                          join cg in db.Set<ContentGenre>() on p.ContentID equals cg.ContentID
                          group cg by cg.GenreID into grp
                          select new { GenreID = grp.Key, Count = grp.Count() })
                         .ToDictionary(x => x.GenreID, x => x.Count);

            var genres = db.Set<Genre>().OrderBy(g => g.GenreID).ToList();
            double total = counts.Values.Sum();

            vm.Genres = new List<GenreStatViewModel>();
            for (int i = 0; i < genres.Count; i++)
            {
                int c;
                counts.TryGetValue(genres[i].GenreID, out c);
                vm.Genres.Add(new GenreStatViewModel
                {
                    Name = genres[i].GenreName,
                    Count = c,
                    Rate = total > 0 ? c / total * 100.0 : 0.0,
                    Color = Palette[i % Palette.Length]
                });
            }

            vm.DonutGradient = BuildGradient(vm.Genres, total);
            return View(vm);
        }

        private static string BuildGradient(List<GenreStatViewModel> genres, double total)
        {
            if (total <= 0) return "#D9D9D9";

            var parts = new List<string>();
            double acc = 0;
            foreach (var g in genres)
            {
                if (g.Count <= 0) continue;
                double start = acc;
                acc += g.Count / total * 100.0;
                parts.Add(string.Format(CultureInfo.InvariantCulture, "{0} {1:0.###}% {2:0.###}%", g.Color, start, acc));
            }
            return "conic-gradient(" + string.Join(", ", parts) + ")";
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}
