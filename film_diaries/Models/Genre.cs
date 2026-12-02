using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace film_diaries.Models
{
    [Table("Genre")]
    public class Genre
    {
        [Key] public int GenreID { get; set; }
        public string GenreName { get; set; }
        public string GenreDescription { get; set; }
    }
}