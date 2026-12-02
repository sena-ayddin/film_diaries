using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace film_diaries.Models
{
    [Table("User")]
    public class User
    {
        [Key] public long UserID { get; set; }

        [Required]
        [StringLength(100)]
        public string UserName { get; set; }

        [Required]
        [EmailAddress]
        [StringLength(150)]
        public string UserEmail { get; set; }

        [Required]
        [StringLength(256)]
        public string UserPasswordHash { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}