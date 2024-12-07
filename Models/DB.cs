using Microsoft.EntityFrameworkCore;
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
    public DbSet<Program> Programs { get; set; }
    public DbSet<Student> Students { get; set; }
    public DbSet<Person> Person { get; set; }
    public DbSet<Member> Member { get; set; }
    public DbSet<Admin> Admin { get; set; }
    public DbSet<Movie> Movie { get; set; }
    public DbSet<MovieCategory> MovieCategory { get; set; }
    public DbSet<ShowTime> ShowTime { get; set; }
    public DbSet<Hall> Hall { get; set; }
    public DbSet<Ticket> Ticket { get; set; }
    public DbSet<SnackOrder> SnackOrder { get; set; }
    public DbSet<Snack> Snack { get; set; }
    public DbSet<SnackCategory> SnackCategory { get; set; }
    public DbSet<Payment> Payment { get; set; }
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

    [MaxLength(50)]
    public string Password { get; set; }

    public string Phone { get; set; }

    [MaxLength(10)]
    public string Role { get; set; }

    [MaxLength(100)]
    public string Address { get; set; }
}

public class Member
{
    [Key]
    public int MemberId { get; set; }

    public DateTime MemberRegistrationDate { get; set; }

    [MaxLength(50)]
    public string MembershipType { get; set; }

    [ForeignKey("Person")]
    public int PersonId { get; set; }

    public Person Person { get; set; }
}

public class Admin
{
    [Key]
    public int AdminId { get; set; }

    [MaxLength(50)]
    public string AdminRole { get; set; }

    [MaxLength(200)]
    public string RoleDescription { get; set; }

    [ForeignKey("Person")]
    public int PersonId { get; set; }

    public Person Person { get; set; }
}

public class Movie
{
    [Key]
    public int MovieId { get; set; }

    [MaxLength(50)]
    public string Duration { get; set; }

    [MaxLength(200)]
    public string Image { get; set; }

    [MaxLength(200)]
    public string MovieDescription { get; set; }

    [MaxLength(500)]
    public string MovieTrailer { get; set; }

    public int MovieCategoryId { get; set; }

    public MovieCategory MovieCategory { get; set; }

    public ICollection<ShowTime> ShowTimes { get; set; }
}

public class MovieCategory
{
    [Key]
    public int MovieCategoryId { get; set; }

    [MaxLength(50)]
    public string MovieCategoryName { get; set; }
}

public class Hall
{
    [Key]
    public int HallId { get; set; }

    public int NumberOfSeats { get; set; }

    [MaxLength(10)]
    public string HallName { get; set; }

    public ICollection<ShowTime> ShowTimes { get; set; }
}

public class Ticket
{
    [Key, MaxLength(10)]
    public string TicketId { get; set; }

    public int ShowTimeId { get; set; }

    public int PersonId { get; set; }

    public double TicketPrice { get; set; }

    public double TotalPrice { get; set; }

    public ShowTime ShowTime { get; set; }

    public Person Person { get; set; }

    public ICollection<SnackOrder> SnackOrders { get; set; } // Navigation property
}

public class ShowTime
{
    [Key]
    public int ShowTimeId { get; set; }

    public int MovieId { get; set; }

    public int HallId { get; set; }

    [DataType(DataType.Date)]
    public DateTime Showdate { get; set; }

    [DataType(DataType.Time)]
    public TimeSpan Showtime { get; set; }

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

    public bool isAvailable { get; set; }

    public SnackCategory SnackCategory { get; set; }

    public ICollection<SnackOrder> SnackOrders { get; set; } // Navigation property
}

public class SnackCategory
{
    [Key]
    public int SnackCategoryId { get; set; }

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

