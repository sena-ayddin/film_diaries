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

        [Required(ErrorMessage = "Genre name is required")]
        [StringLength(100, ErrorMessage = "Genre name must be less than 100 characters")]
        public string GenreName { get; set; }

        [StringLength(500, ErrorMessage = "Description must be less than 500 characters")]
        public string GenreDescription { get; set; }
    }
}