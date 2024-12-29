using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using X.PagedList;

namespace Demo.Models;

// View Models ----------------------------------------------------------------

#nullable disable warnings

public class LoginVM
{
    [StringLength(100)]
    [EmailAddress]
    public string Email { get; set; }

    [StringLength(100, MinimumLength = 5)]
    [DataType(DataType.Password)]
    public string Password { get; set; }

    public bool RememberMe { get; set; }
}

public class RegisterVM
{
    [Required]
    [EmailAddress]
    [Remote("CheckEmail", "Account", ErrorMessage = "Duplicated {0}.")]

    public string Email { get; set; }

    [Required]
    [MinLength(6)]
    public string Password { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; }
}


public class UpdatePasswordVM
{
    [StringLength(100, MinimumLength = 5)]
    [DataType(DataType.Password)]
    [Display(Name = "Current Password")]
    public string Current { get; set; }

    [StringLength(100, MinimumLength = 5)]
    [DataType(DataType.Password)]
    [Display(Name = "New Password")]
    public string New { get; set; }

    [StringLength(100, MinimumLength = 5)]
    [Compare("New")]
    [DataType(DataType.Password)]
    [Display(Name = "Confirm Password")]
    public string Confirm { get; set; }

    public string? Email { get; set; }

    [StringLength(100)]
    public string Name { get; set; }
    public string? QrCodeBase64 { get; set; }
    public string? PhotoURL { get; set; }

}


public class VerifyEmailVM
{
    [Required]
    public string Email { get; set; }
    [Required]
    [StringLength(6, MinimumLength = 6, ErrorMessage = "OTP must be 6 digits.")]
    public string OTP { get; set; }
}
public class VerifyPasswordOTP
{
    [Required]
    public string Email { get; set; }

    [Required]
    [StringLength(6, MinimumLength = 6, ErrorMessage = "OTP must be 6 digits.")]
    public string OTP { get; set; }
}
public class ResetPasswordVM
{
    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Invalid email format.")]
    public string Email { get; set; }
}

public class NewPasswordVM
{
    [Required]
    public string Email { get; set; }

    [Required]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters.")]
    [DataType(DataType.Password)]
    public string NewPassword { get; set; }

    [Required]
    [DataType(DataType.Password)]
    [Compare("NewPassword", ErrorMessage = "Passwords do not match.")]
    public string ConfirmPassword { get; set; }
}

public class UpdateProfileVM
{
    public string? Email { get; set; }

    [StringLength(100)]
    public string Name { get; set; }

    public string Phone { get; set; }

    public string Gender { get; set; }
    public string Race { get; set; }
    public DateTime DateOfBirth{ get; set; }
    public string? PhotoURL { get; set; }

    public IFormFile? Photo { get; set; }
    public string? QrCodeBase64 { get; set; }
}

public class DeleteAccountVM
{
    public string? Email { get; set; }

    [StringLength(100)]
    public string Name { get; set; }

    public string? PhotoURL { get; set; }
    public string? QrCodeBase64 { get; set; }
}

public class MovieInsertVM
{
    [Required(ErrorMessage = "Movie Name is required")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Movie Name must be between 2 and 100 characters")]
    public string? MovieName { get; set; }  // Nullable property

    [Required(ErrorMessage = "Duration is required")]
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
    public int ShowTimeId { get; set; }
}

public class ShowTimeInsertVM
{
    public int ShowTimeId { get; set; }
    public int MovieId { get; set; }
    public int HallId { get; set; }
    public DateTime ShowDate { get; set; }
    public TimeSpan ShowTimeSpan { get; set; }
    public int SeatsAvailable { get; set; }

    public List<ShowTimeItemVM> ShowTimes { get; set; } = new List<ShowTimeItemVM>();
    public List<SelectListItem> Movies { get; set; } = new List<SelectListItem>();
    public List<SelectListItem> Halls { get; set; } = new List<SelectListItem>();
}

public class ShowTimeItemVM
{
    public int MovieId { get; set; }
    public int HallId { get; set; }
    public DateTime ShowDate { get; set; }
    public TimeSpan ShowTimeSpan { get; set; }
    public int SeatsAvailable { get; set; }
}

public class ShowTimeEntry
{
    public int MovieId { get; set; }
    public int HallId { get; set; }
    public DateTime ShowDate { get; set; }
    public TimeSpan ShowTimeSpan { get; set; }
    public int SeatsAvailable { get; set; }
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

public class SnackInsertVM
{
    [Required(ErrorMessage = "The Snack Name field is required.")]
    [MaxLength(100)]
    public string? SnackName { get; set; }

    [Required]
    public decimal? SnackPrice { get; set; }

    [Required]
    public bool IsAvailable { get; set; }

    public string? SnackDescription { get; set; }

    public IFormFile? SnackPhotoURL { get; set; }

    public IPagedList<Snack>? Snacks { get; set; }

    public int? Page { get; set; }

    public int? TotalPurchases { get; set; }
    public decimal? TotalRevenue { get; set; }
    public string? NewSnackName { get; set; }

}

public class SnackUpdateVM
{
    public string SnackId { get; set; }

    [Required]
    [MaxLength(100)]
    public string SnackName { get; set; }

    [Required]
    public decimal SnackPrice { get; set; }

    [Required]
    public bool IsAvailable { get; set; }

    public string? SnackDescription { get; set; }

    public string? ExistingSnackPath { get; set; } // Current image path

    public string? Snack { get; set; }

    public IFormFile? SnackURL { get; set; } // For uploading new image
    public int SnackCategoryId { get; set; }  // Nullable property
}
public class CartItem
{
    public Snack Snack { get; set; }
    public int Quantity { get; set; }
    public decimal Subtotal { get; set; }
}

public class GenerateQRCodeViewModel
{
    public string QRCodeImageUrl { get; set; }
}


public class EmailVM
{
    [StringLength(100)]
    [EmailAddress]
    public string Email { get; set; }

    public string Subject { get; set; }

    public string Body { get; set; }

    public bool IsBodyHtml { get; set; }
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

// Model for the request
public class ClaimOrderRequest
{
    public string QrCodeText { get; set; }
    public class SeatSelectionVM
    {
        public ShowTime? ShowTime { get; set; }
        public List<SeatViewModel>? SeatLayout { get; set; }
    }

    public class SeatViewModel
    {
        public int SeatId { get; set; }
        public string SeatRow { get; set; }
        public string SeatColumn { get; set; }
        public bool IsAvailable { get; set; }
    }
}

public class ReservationDetailsVM
{
    public ShowTime ShowTime { get; set; }
    public IPagedList<SeatReservation> Reservations { get; set; }  // Use IPagedList instead of List
}

public class ShoppingCartViewModel
{
    public List<CartItem> Snacks { get; set; }
    public List<SeatReservationDetail> SeatReservations { get; set; }
}


public class SeatReservationDetail
{
    public string SeatReservationId { get; set; }
    public string TicketId { get; set; }
    public string MovieName { get; set; }
    public string MoviePhoto { get; set; }
    public DateTime ShowDate { get; set; }
    public string HallName { get; set; }
    public List<int> SeatRow { get; set; } // Comma-separated list of seat numbers
    public List<int> SeatColumn { get; set; } // Comma-separated list of seat numbers
    public decimal SeatPrice { get; set; }
}

public class SnackOrderViewModel
{
    public SnackOrder SnackOrder { get; set; }
    public IEnumerable<TicketDetailViewModel> Tickets { get; set; }
    public int SnackOrderId { get; set; }
    public DateOnly Date { get; set; }
    public bool Paid { get; set; }
    public string Status { get; set; }
    public List<SnackItemViewModel> SnackItems { get; set; }
}

public class TicketDetailViewModel
{
    public string TicketId { get; set; }
    public string MovieName { get; set; }
    public string MoviePhoto { get; set; } // Path to movie poster image
    public DateTime ShowDate { get; set; } // Showtime date
    public string HallName { get; set; } // Name of the hall
    public int ShowTimeId { get; set; } // ID of the showtime
    public List<int> SeatRow { get; set; } // Comma-separated list of seat numbers
    public List<int> SeatColumn { get; set; } // Comma-separated list of seat numbers
    public decimal TicketPrice { get; set; } // Price per ticket
    public decimal TotalPrice { get; set; } // Total price for this ticket
    public string PersonName { get; set; }
    public bool IsPayment { get; set; }
}



public class MemberInsertVM
{
    // 会员基本信息字段
    [Required(ErrorMessage = "The Member Name field is required.")]
    [MaxLength(100)]
    public string? MemberName { get; set; }

    [Required(ErrorMessage = "The Email field is required.")]
    [MaxLength(100)]
    [EmailAddress(ErrorMessage = "The Email field must be a valid email address.")]
    public string? MemberEmail { get; set; }

    [Required(ErrorMessage = "The Phone field is required.")]
    [Phone(ErrorMessage = "The Phone field must be a valid phone number.")]
    public string? MemberPhone { get; set; }

    public DateTime? DateOfBirth { get; set; }

    [Required(ErrorMessage = "The Membership Type field is required.")]
    [MaxLength(50)]
    public string? MembershipType { get; set; }

    public string? MemberPhotoURL { get; set; }

    // 分页显示会员数据
    public IPagedList<Member>? Members { get; set; }

    public int? Page { get; set; } // 当前页数
    public int? TotalRegistrations { get; set; } // 总注册会员数
    public string? LatestMemberName { get; set; } // 最新注册会员的名字

    // 会员类型图表数据
    public List<string>? MembershipTypes { get; set; } // 用于图表显示的会员类型
    public List<int>? MembershipCounts { get; set; } // 对应会员类型的统计数量

    // 新增字段
    public int TotalRegistrationsThisWeek { get; set; }
    public int TotalRegistrationsThisMonth { get; set; }

    public Dictionary<int, decimal> TotalSpendPerMember { get; set; } // 保存每个会员的消费总额

    // 将饼图数据拆分成单独的字段
    public int TotalMale { get; set; } // 男性总数
    public int TotalFemale { get; set; } // 女性总数
}



public class MemberUpdateVM
{
    public int MemberId { get; set; }

    [Required(ErrorMessage = "The Member Name field is required.")]
    [MaxLength(100)]
    public string? MemberName { get; set; }

    [Required(ErrorMessage = "The Email field is required.")]
    [MaxLength(100)]
    [EmailAddress(ErrorMessage = "The Email field must be a valid email address.")]
    public string? MemberEmail { get; set; }

    [Required(ErrorMessage = "The Phone field is required.")]
    [Phone(ErrorMessage = "The Phone field must be a valid phone number.")]
    public string? MemberPhone { get; set; }

    public DateTime? DateOfBirth { get; set; }

    [Required(ErrorMessage = "The Membership Type field is required.")]
    [MaxLength(50)]
    public string? MembershipType { get; set; }

    public string? ExistingMemberPhotoPath { get; set; }

    public IFormFile? NewMemberPhoto { get; set; }
}


public class OrderManagementViewModel
{
    public IPagedList<TicketDetailViewModel> Tickets { get; set; }
    public string SearchTerm { get; set; }
    public string Sort { get; set; }
    public string Dir { get; set; }
    public int CurrentPage { get; set; }
}

public class OrderDetailsViewModel
{
    public Ticket Ticket { get; set; }
    public List<SnackOrderViewModel> SnackOrders { get; set; }
    public DateTime? ShowDate { get; set; }  // Add ShowDate
    public TimeSpan? ShowTimeSpan { get; set; }  // Add ShowTimeSpan
}
public class SnackItemViewModel
{
    public string SnackId { get; set; }
    public string SnackName { get; set; }
    public int Quantity { get; set; }
    public decimal TotalPrice { get; set; }
}