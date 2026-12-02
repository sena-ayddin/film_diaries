using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace film_diaries.Models
{
    [Table("WatchListItems")]
    public class WatchListItem
    {
        [Key, Column(Order = 0)] public int WatchListID { get; set; }
        [Key, Column(Order = 1)] public long ContentID { get; set; }
        public DateTime AddedAt { get; set; }
    }
}