using System.Collections.Generic;

namespace film_diaries.ViewModels
{
    public class GenreStatViewModel
    {
        public string Name { get; set; }
        public int Count { get; set; }      // bu turdeki toplam kiralama/satin alma sayisi
        public double Rate { get; set; }    // turun toplam icindeki yuzdesi
        public string Color { get; set; }   // donut dilimi / chip rengi
    }

    public class AdminDashboardViewModel
    {
        public string AdminName { get; set; }
        public int ActiveSubscribers { get; set; }
        public int TotalUsers { get; set; }
        public decimal RentalIncome { get; set; }
        public decimal SubscriptionIncome { get; set; }
        public List<GenreStatViewModel> Genres { get; set; }
        public string DonutGradient { get; set; }
    }
}
