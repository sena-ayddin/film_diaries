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
        public string ContentTitle { get; set; }
        public int ContentDuration { get; set; }
        public string ContentDescription { get; set; }
        public string ContentType { get; set; }
        public string ContentAccessType { get; set; }
        public DateTime ContentReleaseDate { get; set; }
        public string PosterURL { get; set; }
        public string MediaURL { get; set; }
        public string StudioName { get; set; }
        public decimal ContentPrice { get; set; }
    }
}