using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace film_diaries.Models
{
    [Table("Episode")]
    public class Episode
    {
        [Key, Column(Order = 0)] public long ContentID { get; set; }
        [Key, Column(Order = 1)] public int SeasonNumber { get; set; }
        [Key, Column(Order = 2)] public int EpisodeNumber { get; set; }
    }
}