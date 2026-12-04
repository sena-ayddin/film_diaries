using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace film_diaries.ViewModels
{
    public class UserRowViewModel
    {
        public long UserId { get; set; }
        public string UserName { get; set; }
        public DateTime? SubscriptionStart { get; set; }
        public DateTime? SubscriptionEnd { get; set; }
        public bool IsAdmin { get; set; }
        public string DisplayId { get; set; }
    }

    public class RentedContentViewModel
    {
        public long ContentId { get; set; }
        public string Title { get; set; }
        public string PosterUrl { get; set; }
    }

    public class EditUserViewModel
    {
        public long UserId { get; set; }
        public string DisplayId { get; set; }

        [Required(ErrorMessage = "User name is required.")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "User name must be 2-50 characters.")]
        [Display(Name = "User Name")]
        public string UserName { get; set; }

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Enter a valid email address.")]
        [StringLength(100, ErrorMessage = "Email can be at most 100 characters.")]
        [Display(Name = "User Email")]
        public string UserEmail { get; set; }

        // Asagidakiler sadece gosterim icin (formdan gelmez, FillEditDetails ile doldurulur)
        public string SubscriptionPlan { get; set; }
        public DateTime? SubscriptionStart { get; set; }
        public DateTime? SubscriptionEnd { get; set; }
        public string SubscriptionStatus { get; set; }
        public int RentedContentCount { get; set; }

        [RegularExpression("^(User|Admin)$", ErrorMessage = "Role must be User or Admin.")]
        public string Role { get; set; }
        public List<RentedContentViewModel> RentedContents { get; set; }
    }

    public class AddUserViewModel
    {
        [Required(ErrorMessage = "Full name is required.")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Full name must be 2-50 characters.")]
        [Display(Name = "User Full Name")]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Enter a valid email address.")]
        [StringLength(100, ErrorMessage = "Email can be at most 100 characters.")]
        [Display(Name = "User Email")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Password is required.")]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "Password must be at least 8 characters.")]
        [RegularExpression(@"^(?=.*[A-Za-z])(?=.*\d).+$", ErrorMessage = "Password must contain a letter and a number.")]
        [DataType(DataType.Password)]
        [Display(Name = "User Password")]
        public string Password { get; set; }

        [Required(ErrorMessage = "Choose a role.")]
        [RegularExpression("^(User|Admin)$", ErrorMessage = "Role must be User or Admin.")]
        public string Role { get; set; }
    }

    public class AdminUserIndexViewModel
    {
        public string Query { get; set; }
        public List<UserRowViewModel> Users { get; set; }
        public EditUserViewModel Edit { get; set; }
        public AddUserViewModel Add { get; set; }
    }
}