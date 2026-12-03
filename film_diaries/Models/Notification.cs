using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace film_diaries.Models
{
    [Table("Notifications")]
    public class Notification
    {
        [Key] public int NotificationID { get; set; }

        [Required]
        public int AdminID { get; set; }

        [Required(ErrorMessage = "Title is required")]
        [StringLength(200, ErrorMessage = "Title must be less than 200 characters")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Message is required")]
        [StringLength(1000, ErrorMessage = "Message must be less than 1000 characters")]
        public string Message { get; set; }

        [Required]
        public DateTime SendAt { get; set; }

        [Required(ErrorMessage = "Audience is required")]
        [StringLength(50)]
        public string Audience { get; set; }
    }
}