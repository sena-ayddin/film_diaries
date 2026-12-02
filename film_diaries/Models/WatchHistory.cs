using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace film_diaries.Models
{
    [Table("WatchHistory")]
    public class WatchHistory
    {
        [Key] public int WatchHistoryID { get; set; }
        public long UserID { get; set; }
    }
}