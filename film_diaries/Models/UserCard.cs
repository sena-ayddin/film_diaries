using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace film_diaries.Models
{
    [Table("SavedCard")]
    public class UserCard
    {
        [Key]
        public int CardID { get; set; }

        [Required]
        public long UserID { get; set; }

        [Required]
        [StringLength(40)]
        public string Bank { get; set; }

        [Required]
        [StringLength(4)]
        public string Last4 { get; set; }

        [StringLength(10)]
        public string Expiry { get; set; }

        public DateTime AddedAt { get; set; }

        [ForeignKey("UserID")]
        public virtual User User { get; set; }
    }
}