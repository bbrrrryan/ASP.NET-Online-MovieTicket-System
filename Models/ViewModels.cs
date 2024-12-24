using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.Rendering;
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

        public IFormFile? Image { get; set; }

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



        public string? ExistingImagePath { get; set; } // 当前图片路径

        [MaxLength(200, ErrorMessage = "Description cannot exceed 200 characters")]
        public string? Description { get; set; }

        [Range(0.01, 9999.99)]
        [RegularExpression(@"\d+(\.\d{1,2})?", ErrorMessage = "Invalid {0} format.")]
        public decimal Price { get; set; }

        [MaxLength(500, ErrorMessage = "Trailer URL cannot exceed 500 characters")]
        [DataType(DataType.Url, ErrorMessage = "Invalid URL format")]
        public string? Trailer { get; set; }

        [Required(ErrorMessage = "Category is required")]
        public int Category { get; set; }

        public string? Image { get; set; }

        public IFormFile? ImageURL { get; set; } // 用于上传新图片

        public List<Movie> Movies { get; set; } = new List<Movie>();

        public List<MovieCategory> MovieCategories { get; set; } = new List<MovieCategory>();
    }

    public class HallInsertVM
    {
        [Required(ErrorMessage = "Hall Name is required")]
        [StringLength(100, MinimumLength = 2)]
        public string HallName { get; set; }  // Nullable property

        [Required(ErrorMessage = "Number of seats is required")]
        public int NumberOfSeats { get; set; }  // Nullable property

        public IPagedList<Hall>? Halls { get; set; } // Update to IPagedList
    }

    public class HallUpdateVM
    {
        public int HallId { get; set; }

        [Required(ErrorMessage = "Hall Name is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Hall Name must be between 2 and 100 characters")]
        public string HallName { get; set; }  // Hall Name

        [Required(ErrorMessage = "Number of seats is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Number of seats must be at least 1")]
        public int NumberOfSeats { get; set; }  // Number of seats
        public List<Hall> Halls { get; set; } = new List<Hall>();
    }

    public class HallAvailabilityVM
    {
        public int HallId { get; set; }
        public string HallName { get; set; }
        public bool IsAvailable { get; set; }
        public string CurrentMovie { get; set; } // New property for the currently showing movie
    }

    public class ShowTimeManagementVM
    {
        public IPagedList<ShowTime> ShowTimes { get; set; } // Update to IPagedList
    }

    public class ShowTimeInsertVM
    {
        public int ShowTimeId { get; set; }
        public int MovieId { get; set; }
        public int HallId { get; set; }
        public DateTime ShowDate { get; set; }
        public TimeSpan ShowTimeSpan { get; set; }
        public int SeatsAvailable { get; set; }

        public List<SelectListItem> Movies { get; set; } = new List<SelectListItem>();
        public List<SelectListItem> Halls { get; set; } = new List<SelectListItem>();
    }

    public class ShowTimeUpdate
    {
        [Required]
        public int ShowTimeId { get; set; }

        [Required]
        [ForeignKey("Movie")]
        public int MovieId { get; set; }

        [Required]
        [ForeignKey("Hall")]
        public int HallId { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime ShowDate { get; set; }

        [Required]
        [DataType(DataType.Time)]
        public TimeSpan ShowTimeSpan { get; set; }

        [Required]
        public int SeatsAvailable { get; set; }

        public List<SelectListItem> Movies { get; set; } = new List<SelectListItem>();
        public List<SelectListItem> Halls { get; set; } = new List<SelectListItem>();
    }

    public class ShowTimeDetailsVM
    {
        public string HallName { get; set; }
        public ShowTime ShowTimeDetails { get; set; }
    }


    public class SnackCategoryInsertVM
        {
            [Required(ErrorMessage = "Category Name is required")]
            [StringLength(100, MinimumLength = 2, ErrorMessage = "Category Name must be between 2 and 100 characters")]
            public string? Name { get; set; }  // Make Name nullable
        }

    public class SeatManagementVM
    {
        public int ShowTimeId { get; set; }
        public string MovieName { get; set; }
        public string HallName { get; set; }
        public List<SeatVM> Seats { get; set; }
    }

    public class SeatVM
    {
        public int SeatId { get; set; }
        public int ShowTimeId { get; set; }
        public string SeatNumber { get; set; }
        public bool IsAvailable { get; set; }

        public virtual ShowTime ShowTime { get; set; }
    }
}
