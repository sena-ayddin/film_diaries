using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web;

namespace film_diaries.ViewModels
{
    public class ContentRowViewModel
    {
        public long ContentId { get; set; }
        public string Name { get; set; }
        public DateTime ReleaseDate { get; set; }
        public string ContentType { get; set; }
    }

    public class GenreOptionViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }

    // Hem "Edit Content" hem "Add Content" formu bunu kullanir.
    public class ContentFormViewModel
    {
        public long ContentId { get; set; }

        [Required(ErrorMessage = "Content name is required.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Content name must be 2-100 characters.")]
        [Display(Name = "Content Name")]
        public string ContentName { get; set; }

        [Required(ErrorMessage = "Studio name is required.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Studio name must be 2-100 characters.")]
        [Display(Name = "Studio Name")]
        public string StudioName { get; set; }

        [Required(ErrorMessage = "Release date is required.")]
        [DataType(DataType.Date)]
        public DateTime? ReleaseDate { get; set; }

        [Required(ErrorMessage = "Choose a content type.")]
        [RegularExpression("^(Movie|Series)$", ErrorMessage = "Content type must be Movie or Series.")]
        public string ContentType { get; set; }

        // string: Turkce (virgullu) bilgisayarlarda "49.90" / "49,90" sorunu yasanmasin diye
        [Required(ErrorMessage = "Price is required.")]
        [RegularExpression(@"^\d{1,4}([.,]\d{1,2})?$", ErrorMessage = "Enter a price like 49.90 (max 9999.99).")]
        [Display(Name = "Content Price")]
        public string Price { get; set; }

        [Required(ErrorMessage = "Video URL is required.")]
        [StringLength(300, ErrorMessage = "Video URL can be at most 300 characters.")]
        [RegularExpression(@"^(https?://|~?/).+$", ErrorMessage = "Enter a full link (https://...) or a site path (/media/...).")]
        [Display(Name = "Video URL")]
        public string VideoUrl { get; set; }

        // Her sezonun bolum sayisi, virgulle: "5,7,3" = 3 sezon (5, 7 ve 3 bolum). Sadece diziler icin.
        public string EpisodeStructure { get; set; }

        public List<int> SelectedGenreIds { get; set; }

        // Formdan gelen dosya; veritabanina yol (PosterURL) olarak yazilir
        public HttpPostedFileBase PosterFile { get; set; }
        public string CurrentPosterUrl { get; set; }

        public List<GenreOptionViewModel> AllGenres { get; set; }
    }

    public class AdminContentIndexViewModel
    {
        public string Query { get; set; }
        public List<ContentRowViewModel> Rows { get; set; }
        public ContentFormViewModel Edit { get; set; }
        public ContentFormViewModel Add { get; set; }
    }
}
