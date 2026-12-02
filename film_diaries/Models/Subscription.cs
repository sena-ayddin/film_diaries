using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace film_diaries.Models
{
    [Table("Subscription")]
    public class Subscription
    {
        [Key] public int SubscriptionID { get; set; }
        public long UserID { get; set; }
        public DateTime StartAt { get; set; }
        public DateTime? EndAt { get; set; }
        public DateTime? CancelledAt { get; set; }
        public decimal MonthlyFee { get; set; }
        public string Status { get; set; }
    }
}