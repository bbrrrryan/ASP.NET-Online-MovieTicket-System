using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using X.PagedList;

namespace Demo.Models
{

    // ViewModel for inserting a movie
    public class MovieInsertVM
    {
        [Required(ErrorMessage = "Movie Name is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Movie Name must be between 2 and 100 characters")]
        public string? MovieName { get; set; }  // Nullable property

        [Required(ErrorMessage = "Duration is required")]
        [RegularExpression(@"^\d{1,3}:[0-5]\d$", ErrorMessage = "Duration must be in the format HH:MM")]
        public string? Duration { get; set; }  // Nullable property

        public IFormFile? Banner { get; set; }

        public IFormFile? Poster { get; set; }

        public DateOnly ReleaseDate { get; set; }

        public int NumOfPurchase { get; set; }

        [MaxLength(200, ErrorMessage = "Description cannot exceed 200 characters")]
        public string? Description { get; set; }  // Nullable property

        [Range(0.01, 9999.99)]
        [RegularExpression(@"\d+(\.\d{1,2})?", ErrorMessage = "Invalid {0} format.")]
        public decimal Price { get; set; }

        [MaxLength(500, ErrorMessage = "Trailer URL cannot exceed 500 characters")]
        [DataType(DataType.Url, ErrorMessage = "Invalid URL format")]
        public string? Trailer { get; set; }  // Nullable property

        [Required(ErrorMessage = "Category is required")]
        public int Category { get; set; }  // Nullable property

        public IPagedList<Movie>? Movies { get; set; }
        public List<MovieCategory> MovieCategories { get; set; } = new List<MovieCategory>();

        public int? Page { get; set; }  // Add this property to handle pagination


    }

    public class MovieUpdateVM
    {
        public int MovieId { get; set; }

        [Required(ErrorMessage = "Movie Name is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Movie Name must be between 2 and 100 characters")]
        public string? MovieName { get; set; }

        [Required(ErrorMessage = "Duration is required")]
        [RegularExpression(@"^\d{1,3}:[0-5]\d$", ErrorMessage = "Duration must be in the format HH:MM")]
        public string? Duration { get; set; }

        [MaxLength(200, ErrorMessage = "Description cannot exceed 200 characters")]
        public string? Description { get; set; }

        public DateOnly ReleaseDate { get; set; }

        [Range(0.01, 9999.99)]
        [RegularExpression(@"\d+(\.\d{1,2})?", ErrorMessage = "Invalid {0} format.")]
        public decimal Price { get; set; }

        [MaxLength(500, ErrorMessage = "Trailer URL cannot exceed 500 characters")]
        [DataType(DataType.Url, ErrorMessage = "Invalid URL format")]
        public string? Trailer { get; set; }

        [Required(ErrorMessage = "Category is required")]
        public int Category { get; set; }

        public string? ExistingBannerPath { get; set; } // 当前图片路径

        public string? Banner { get; set; }

        public IFormFile? BannerURL { get; set; } // 用于上传新图片

        public string? ExistingPosterPath { get; set; } // 当前图片路径

        public string? Poster { get; set; }

        public IFormFile? PosterURL { get; set; } // 用于上传新图片

        public int NumOfPurchase { get; set; }

        public List<Movie> Movies { get; set; } = new List<Movie>();

        public List<MovieCategory> MovieCategories { get; set; } = new List<MovieCategory>();
    }



    public class SnackCategoryInsertVM
        {
            [Required(ErrorMessage = "Category Name is required")]
            [StringLength(100, MinimumLength = 2, ErrorMessage = "Category Name must be between 2 and 100 characters")]
            public string? Name { get; set; }  // Make Name nullable
        }

}


