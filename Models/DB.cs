using Microsoft.EntityFrameworkCore;
using Stripe.Climate;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Net.Sockets;

namespace Demo.Models;

#nullable disable warnings

public class DB : DbContext
{
    public DB(DbContextOptions<DB> options) : base(options) { }

    // DbSet
    public DbSet<Person> Persons { get; set; }
    public DbSet<Member> Members { get; set; }
    public DbSet<Admin> Admins { get; set; }
    public DbSet<Otp> Otps { get; set; }
    public DbSet<Movie> Movies { get; set; }
    public DbSet<MovieCategory> MovieCategories { get; set; }
    public DbSet<ShowTime> ShowTimes { get; set; }
    public DbSet<Hall> Halls { get; set; }
    public DbSet<Ticket> Tickets { get; set; }
    public DbSet<SnackOrder> SnackOrders { get; set; }
    public DbSet<Snack> Snacks { get; set; }
    public DbSet<Seat> Seats { get; set; }
    public DbSet<SeatReservation> SeatReservations { get; set; }
    public DbSet<SnackItem> SnackItems { get; set; }
}

public class Person
{
    [Key]
    public int PersonId { get; set; }

    [MaxLength(100)]
    public string Name { get; set; }

    [MaxLength(100)]
    public string Email { get; set; }

    [MaxLength(256)]
    public string Password { get; set; }

    public string? Phone { get; set; }

    [MaxLength(10)]
    public string Role { get; set; }

    public string? Gender { get; set; }

    public string? Race { get; set; }

    public bool IsActive { get; set; } = false;

}

public class Member : Person
{
    public int MemberId { get; set; }

    public DateTime DateOfBirth { get; set; }
    public DateTime MemberRegistrationDate { get; set; }

    [MaxLength(50)]
    public string MembershipType { get; set; }

    public string? MemberPhotoURL { get; set; }
}

public class Admin : Person
{
    public int AdminId { get; set; }

    [MaxLength(50)]
    public string AdminRole { get; set; }

    [MaxLength(200)]
    public string RoleDescription { get; set; }

    public string? AdminPhotoURL { get; set; }
}

public class Otp
{
    [Key]
    public int ActivationId { get; set; }

    [ForeignKey("Person")]
    public int PersonId { get; set; }

    [MaxLength(100)]
    public string Email { get; set; }

    [MaxLength(6)]
    public string OTP { get; set; }

    public DateTime GeneratedTime { get; set; }

    public DateTime ExpiryTime { get; set; }

    public bool IsActivated { get; set; } = false;

    [MaxLength(100)]
    public string? Purpose { get; set; }

    public Person Person { get; set; }
}

public class Movie
{
    [Key]
    public int MovieId { get; set; }

    [Required, MaxLength(50)]
    public string Duration { get; set; }

    [MaxLength(100)]
    public string MovieName { get; set; }

    [MaxLength(200)]
    public string MoviePoster { get; set; }

    [MaxLength(200)]
    public string MovieBanner { get; set; }

    [MaxLength(500)]
    public string Description { get; set; }

    [Precision(6, 2)]
    public decimal Price { get; set; }

    [MaxLength(500)]
    public string Trailer { get; set; }

    [Required]
    public DateOnly ReleaseDate { get; set; }

    public int NumOfPurchase { get; set; }

    [Range(1, 5)]
    [Precision(5, 4)]
    public decimal AverageRating { get; set; }

    public int RatingCount { get; set; }

    [ForeignKey("MovieCategory")]
    public int MovieCategoryId { get; set; }

    public MovieCategory MovieCategory { get; set; }

    public ICollection<ShowTime> ShowTimes { get; set; }


}

public class MovieCategory
{
    [Key]
    public int MovieCategoryId { get; set; }

    [Required, MaxLength(50)]
    public string Name { get; set; }
}

public class Hall
{
    [Key]
    public int HallId { get; set; }

    public int NumberOfSeats { get; set; }

    [Required, MaxLength(10)]
    public string Name { get; set; }

    public ICollection<Seat> Seats { get; set; }

    public ICollection<ShowTime> ShowTimes { get; set; }
}

public class Ticket
{
    [Key, MaxLength(10)]
    public string TicketId { get; set; }

    [ForeignKey("Person")]
    public int PersonId { get; set; }

    [Precision(6, 2)]
    public decimal TicketPrice { get; set; }

    [Precision(6, 2)]
    public decimal TotalPrice { get; set; }

    public bool IsPayment { get; set; }

    public Person Person { get; set; }

    public ICollection<SeatReservation> SeatReservations { get; set; }
}


public class ShowTime
{
    [Key]
    public int ShowTimeId { get; set; }

    [ForeignKey("Movie")]
    public int MovieId { get; set; }

    [ForeignKey("Hall")]
    public int HallId { get; set; }

    [DataType(DataType.Date)]
    public DateTime ShowDate { get; set; }

    [DataType(DataType.Time)]
    public TimeSpan ShowTimeSpan { get; set; }

    public int SeatsAvailable { get; set; }

    public Movie Movie { get; set; }

    public Hall Hall { get; set; }

    public virtual ICollection<SeatReservation> SeatReservations { get; set; }
}

public class SnackOrder
{
    [Key]
    public int SnackOrderId { get; set; }
    [ForeignKey("Ticket")]
    public string TicketId { get; set; }
    public DateOnly Date { get; set; }
    public bool Paid { get; set; }
    public int PersonId { get; set; }
    public string Status { get; set; } // e.g., "not claimed", "claimed"
    public string MemberEmail { get; set; }
    public string? StripeSessionId { get; set; }

    [DeleteBehavior(DeleteBehavior.NoAction)]
    public Ticket Ticket { get; set; }

    [DeleteBehavior(DeleteBehavior.NoAction)]
    public Person Person { get; set; }

    public List<SnackItem> SnackItems { get; set; }
}


public class Snack
{
    [Key]
    public string SnackId { get; set; }

    public string SnackName { get; set; }

    [Precision(6, 2)]
    public decimal SnackPrice { get; set; }

    public bool IsAvailable { get; set; }

    public string SnackPhotoURL { get; set; }

    [MaxLength(200)]
    public string SnackDescription { get; set; }

    // Navigation properties
    public List<SnackItem> SnackItems { get; set; }
}

public class SnackItem
{
    [Key]
    public int SnackItemId { get; set; }

    public int SnackOrderId { get; set; } 
    public string SnackId { get; set; }

    public int Quantity { get; set; }

    [Precision(6, 2)]
    public decimal totalprice { get; set; }

    public SnackOrder SnackOrder { get; set; }
    public Snack Snack { get; set; }
}

public class SeatReservation
{
    [Key]
    public string ReservationId { get; set; }
    public int SeatId { get; set; }
    public int ShowTimeId { get; set; }
    public int PersonId { get; set; }
    public bool IsReservation { get; set; }
    public bool IsNotified { get; set; }  // New field
    public DateTime ReservationDate { get; set; }

    [DeleteBehavior(DeleteBehavior.NoAction)]
    public Seat Seat { get; set; }

    [DeleteBehavior(DeleteBehavior.NoAction)]
    public ShowTime ShowTime { get; set; }

    [DeleteBehavior(DeleteBehavior.NoAction)]
    public Person Person { get; set; }

    [ForeignKey("Ticket")]
    public string TicketId { get; set; }

    [DeleteBehavior(DeleteBehavior.Cascade)]
    public Ticket Ticket { get; set; }
}


public class Seat
{
    [Key]
    public int SeatId { get; set; }

    [ForeignKey("Hall")]
    public int HallId { get; set; }

    public int SeatRow { get; set; }

    public int SeatColumn { get; set; }

    public bool IsAvailable { get; set; }

    public Hall Hall { get; set; }
}



