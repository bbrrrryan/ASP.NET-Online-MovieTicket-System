using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Net.Sockets;

namespace Demo.Models;

#nullable disable warnings

public class DB : DbContext
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<SeatReservation>()
            .HasOne(sr => sr.Seat)
            .WithMany()
            .HasForeignKey(sr => sr.SeatId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<SeatReservation>()
            .HasOne(sr => sr.ShowTime)
            .WithMany()
            .HasForeignKey(sr => sr.ShowTimeId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<SeatReservation>()
            .HasOne(sr => sr.Person)
            .WithMany()
            .HasForeignKey(sr => sr.PersonId)
            .OnDelete(DeleteBehavior.NoAction);
    }

    public DB(DbContextOptions<DB> options) : base(options) { }

    // DbSet
    public DbSet<Program> Programs { get; set; }
    public DbSet<Student> Students { get; set; }
    public DbSet<Person> Persons { get; set; }
    public DbSet<Member> Members { get; set; }
    public DbSet<Admin> Admins { get; set; }
    public DbSet<Movie> Movies { get; set; }
    public DbSet<MovieCategory> MovieCategories { get; set; }
    public DbSet<ShowTime> ShowTimes { get; set; }
    public DbSet<Hall> Halls { get; set; }
    public DbSet<Ticket> Tickets { get; set; }
    public DbSet<SnackOrder> SnackOrders { get; set; }
    public DbSet<Snack> Snacks { get; set; }
    public DbSet<SnackCategory> SnackCategories { get; set; }
    public DbSet<Payment> Payments { get; set; }

}

// Entity Classes -------------------------------------------------------------
public class Program
{
    // Column
    [Key, MaxLength(3)]
    public string Id { get; set; }
    [MaxLength(100)]
    public string Name { get; set; }

    // Navigation
    public List<Student> Students { get; set; } = [];
}

public class Student
{
    // Column
    [Key, MaxLength(10)]
    public string Id { get; set; }
    [MaxLength(100)]
    public string Name { get; set; }
    [MaxLength(1)]
    public string Gender { get; set; }

    // FK
    public string ProgramId { get; set; }

    // Navigation
    public Program Program { get; set; }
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

    public string Phone { get; set; }

    [MaxLength(10)]
    public string Role { get; set; }

    [MaxLength(100)]
    public string Address { get; set; }
}

public class Member : Person
{
    public int MemberId { get; set; }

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

public class Movie
{
    [Key]
    public int MovieId { get; set; }

    public string MovieName { get; set; }

    [Required, MaxLength(50)]
    public string Duration { get; set; }

    [MaxLength(200)]
    public string Image { get; set; }

    [MaxLength(200)]
    public string Description { get; set; }

    [Precision(6, 2)]
    public decimal Price { get; set; }

    [MaxLength(500)]
    public string Trailer { get; set; }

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

    public ICollection<ShowTime> ShowTimes { get; set; }
}

public class Ticket
{
    [Key, MaxLength(10)]
    public string TicketId { get; set; }

    [ForeignKey("ShowTime")]
    public int ShowTimeId { get; set; }

    [ForeignKey("Person")]
    public int PersonId { get; set; }

    [Required]
    public double TicketPrice { get; set; }

    [Required]
    public double TotalPrice { get; set; }

    public ShowTime ShowTime { get; set; }

    public Person Person { get; set; }

    public ICollection<SnackOrder> SnackOrders { get; set; }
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
}

public class SnackOrder
{
    [Key]
    public int SnackOrderId { get; set; }

    public string TicketId { get; set; }

    public int SnackId { get; set; }

    public int Quantity { get; set; }

    public Ticket Ticket { get; set; }

    public Snack Snack { get; set; }
}

public class Snack
{
    [Key]
    public int SnackId { get; set; }

    public int SnackCategoryId { get; set; }

    public string SnackName { get; set; }

    public double SnackPrice { get; set; }

    public bool IsAvailable { get; set; }

    public SnackCategory SnackCategory { get; set; }

    public ICollection<SnackOrder> SnackOrders { get; set; }

    public string SnackPhotoURL { get; set; }

}

public class SnackCategory
{
    [Key]
    public int SnackCategoryId { get; set; }

    [Required, MaxLength(50)]
    public string SnackCategoryName { get; set; }
}

public class Payment
{
    [Key, MaxLength(10)]
    public string PaymentId { get; set; }

    [MaxLength(10)]
    public string PaymentType { get; set; }

    public DateTime PaymentDate { get; set; }

    public string TicketId { get; set; }

    public Ticket Ticket { get; set; }
}

public class SeatReservation
{
    [Key]
    public int ReservationId { get; set; }
    public int SeatId { get; set; }
    public int ShowTimeId { get; set; }
    public int PersonId { get; set; }

    public DateTime ReservationDate { get; set; }

    [DeleteBehavior(DeleteBehavior.NoAction)]
    public Seat Seat { get; set; }

    [DeleteBehavior(DeleteBehavior.NoAction)]
    public ShowTime ShowTime { get; set; }

    [DeleteBehavior(DeleteBehavior.NoAction)]
    public Person Person { get; set; }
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