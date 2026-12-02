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

        [Required]
        [StringLength(200)]
        public string ContentTitle { get; set; }

        [Range(1, 1000)]
        public int ContentDuration { get; set; }

        public string ContentDescription { get; set; }

        [Required]
        [StringLength(50)]
        public string ContentType { get; set; }

        [Required]
        [StringLength(50)]
        public string ContentAccessType { get; set; }

        public DateTime ContentReleaseDate { get; set; }
        public string PosterURL { get; set; }
        public string MediaURL { get; set; }
        public string StudioName { get; set; }

        [Range(0, 10000)]
        public decimal ContentPrice { get; set; }
    }
}