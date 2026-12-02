using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace film_diaries.Models
{
    [Table("UserNotification")]
    public class UserNotification
    {
        [Key, Column(Order = 0)] public int NotificationID { get; set; }
        [Key, Column(Order = 1)] public long UserID { get; set; }
        public bool IsRead { get; set; }
        public DateTime? ReadAt { get; set; }
    }
}