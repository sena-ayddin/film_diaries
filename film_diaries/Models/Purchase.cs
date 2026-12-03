using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace film_diaries.Models
{
    [Table("Purchase")]
    public class Purchase
    {
        [Key] public int PurchaseID { get; set; }

        [Required]
        public long UserID { get; set; }

        [Required]
        public long ContentID { get; set; }

        [Required]
        public DateTime PurchaseDate { get; set; }

        [Required(ErrorMessage = "Purchase price is required")]
        [Range(0, 10000, ErrorMessage = "Price must be between 0 and 10000")]
        public decimal PurchasePrice { get; set; }
    }
}