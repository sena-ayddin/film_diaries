using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace film_diaries.Models
{
    [Table("WatchHistoryItems")]
    public class WatchHistoryItem
    {
        [Key, Column(Order = 0)] public int WatchHistoryID { get; set; }
        [Key, Column(Order = 1)] public long ContentID { get; set; }
        public bool Completed { get; set; }
        public DateTime LastWatchedAt { get; set; }
        public int StoppedAt { get; set; }
        public int? SeasonNumber { get; set; }
        public int? EpisodeNumber { get; set; }
    }
}