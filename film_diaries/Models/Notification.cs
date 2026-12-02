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
        public int AdminID { get; set; }
        public string Title { get; set; }
        public string Message { get; set; }
        public DateTime SendAt { get; set; }
        public string Audience { get; set; }
    }
}