using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace film_diaries.Models
{
    [Table("WatchList")]
    public class WatchList
    {
        [Key] public int WatchListID { get; set; }
        public long UserID { get; set; }
    }
}