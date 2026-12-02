using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace film_diaries.Models
{
    [Table("ContentGenre")]
    public class ContentGenre
    {
        [Key, Column(Order = 0)] public long ContentID { get; set; }
        [Key, Column(Order = 1)] public int GenreID { get; set; }
    }
}