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

        [Required]
        public long UserID { get; set; }

        [Required]
        public DateTime StartAt { get; set; }

        public DateTime? EndAt { get; set; }
        public DateTime? CancelledAt { get; set; }

        [Required(ErrorMessage = "Monthly fee is required")]
        [Range(0, 10000, ErrorMessage = "Monthly fee must be between 0 and 10000")]
        public decimal MonthlyFee { get; set; }

        [Required(ErrorMessage = "Status is required")]
        [StringLength(50)]
        public string Status { get; set; }
    }
}