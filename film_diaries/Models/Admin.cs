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

        [Required(ErrorMessage = "Admin name is required")]
        [StringLength(100, ErrorMessage = "Admin name must be less than 100 characters")]
        public string AdminName { get; set; }

        [Required(ErrorMessage = "Admin email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        [StringLength(150, ErrorMessage = "Email must be less than 150 characters")]
        public string AdminEmail { get; set; }

        [Required(ErrorMessage = "Password is required")]
        [StringLength(256)]
        public string AdminPasswordHash { get; set; }
    }
}