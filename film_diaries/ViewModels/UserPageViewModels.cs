using System;
using System.Collections.Generic;
using film_diaries.Models;

namespace film_diaries.ViewModels
{
    public class HistoryRow
    {
        public Content Content { get; set; }
        public int Percent { get; set; }
        public bool Completed { get; set; }
        public DateTime LastWatchedAt { get; set; }
    }

    public class WatchHistoryPageViewModel
    {
        public List<HistoryRow> Rows { get; set; }
        public List<Notification> Notifications { get; set; }
        public List<Content> Recommended { get; set; }
    }

    public class PurchaseRow
    {
        public Content Content { get; set; }
        public DateTime PurchaseDate { get; set; }
        public decimal Price { get; set; }
    }

    public class SavedCard
    {
        public string Bank { get; set; }
        public string Last4 { get; set; }
    }

    public class SubscriptionPageViewModel
    {
        public List<SavedCard> Cards { get; set; }
        public Subscription Active { get; set; }
        public List<Content> Posters { get; set; }
        public List<PurchaseRow> Purchases { get; set; }
        public decimal MonthlyFee { get; set; }
    }
}