using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace film_diaries.Models
{
    [Table("Admin")]
    public class Admin
    {
        [Key] public int AdminID { get; set; }

        [Required]
        [StringLength(100)]
        public string AdminName { get; set; }

        [Required]
        [EmailAddress]
        [StringLength(150)]
        public string AdminEmail { get; set; }

        [Required]
        [StringLength(256)]
        public string AdminPasswordHash { get; set; }
    }
}