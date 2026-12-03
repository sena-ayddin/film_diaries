using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace film_diaries.Models
{
    [Table("Content")]
    public class Content
    {
        [Key] public long ContentID { get; set; }

        [Required(ErrorMessage = "Content title is required")]
        [StringLength(200, ErrorMessage = "Title must be less than 200 characters")]
        public string ContentTitle { get; set; }

        [Required(ErrorMessage = "Duration is required")]
        [Range(1, 1000, ErrorMessage = "Duration must be between 1 and 1000 minutes")]
        public int ContentDuration { get; set; }

        public string ContentDescription { get; set; }

        [Required(ErrorMessage = "Content type is required")]
        [StringLength(50)]
        public string ContentType { get; set; }

        [Required(ErrorMessage = "Access type is required")]
        [StringLength(50)]
        public string ContentAccessType { get; set; }

        [Required(ErrorMessage = "Release date is required")]
        public DateTime ContentReleaseDate { get; set; }

        public string PosterURL { get; set; }
        public string MediaURL { get; set; }
        public string StudioName { get; set; }

        [Range(0, 10000, ErrorMessage = "Price must be between 0 and 10000")]
        public decimal ContentPrice { get; set; }
    }
}