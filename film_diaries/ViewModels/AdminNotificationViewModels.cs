using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace film_diaries.ViewModels
{
    public static class AudienceHelper
    {
        public static string Label(string audience)
        {
            switch (audience)
            {
                case "LoggedIn": return "Logged in Users";
                case "Subscribed": return "Subscribed Users";
                default: return "General";
            }
        }
    }

    public class NotificationRowViewModel
    {
        public int NotificationId { get; set; }
        public string Title { get; set; }
        public DateTime SendAt { get; set; }
        public string Audience { get; set; }
        public string AdminName { get; set; }
    }

    // Hem "Edit Notification" hem "Add Notification" formu bunu kullanir.
    public class NotificationFormViewModel
    {
        public int NotificationId { get; set; }

        [Required(ErrorMessage = "Title is required.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Title must be 2-100 characters.")]
        [Display(Name = "Notification Title")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Description is required.")]
        [StringLength(1000, MinimumLength = 5, ErrorMessage = "Description must be 5-1000 characters.")]
        public string Message { get; set; }

        [Required(ErrorMessage = "Date is required.")]
        public DateTime? SendAt { get; set; }

        [Required(ErrorMessage = "Choose who receives this notification.")]
        [RegularExpression("^(General|LoggedIn|Subscribed)$", ErrorMessage = "Choose General, Logged in Users or Subscribed Users.")]
        public string Audience { get; set; }

        [Required(ErrorMessage = "Admin name is required.")]
        [StringLength(50, ErrorMessage = "Admin name can be at most 50 characters.")]
        [Display(Name = "Admin Name")]
        public string AdminName { get; set; }
    }

    public class AdminNotificationIndexViewModel
    {
        public string Query { get; set; }
        public List<NotificationRowViewModel> Rows { get; set; }
        public NotificationFormViewModel Edit { get; set; }
        public NotificationFormViewModel Add { get; set; }
    }
}
