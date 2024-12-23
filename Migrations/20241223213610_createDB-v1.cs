using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Demo.Migrations
{
    /// <inheritdoc />
<<<<<<<< HEAD:Migrations/20241223213610_createDB-v1.cs
    public partial class createDBv1 : Migration
========
    public partial class CreateDB : Migration
>>>>>>>> origin/bryan:Migrations/20241223201827_CreateDB.cs
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Halls",
                columns: table => new
                {
                    HallId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NumberOfSeats = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Halls", x => x.HallId);
                });

            migrationBuilder.CreateTable(
                name: "MovieCategories",
                columns: table => new
                {
                    MovieCategoryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MovieCategories", x => x.MovieCategoryId);
                });

            migrationBuilder.CreateTable(
                name: "Persons",
                columns: table => new
                {
                    PersonId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Password = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Role = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Gender = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Race = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Discriminator = table.Column<string>(type: "nvarchar(8)", maxLength: 8, nullable: false),
                    AdminId = table.Column<int>(type: "int", nullable: true),
                    AdminRole = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    RoleDescription = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    AdminPhotoURL = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MemberId = table.Column<int>(type: "int", nullable: true),
                    DateOfBirth = table.Column<DateTime>(type: "datetime2", nullable: true),
                    MemberRegistrationDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    MembershipType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    MemberPhotoURL = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Persons", x => x.PersonId);
                });

            migrationBuilder.CreateTable(
                name: "Snacks",
                columns: table => new
                {
                    SnackId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    SnackName = table.Column<string>(type: "nvarchar(max)", nullable: false),
<<<<<<<< HEAD:Migrations/20241223213610_createDB-v1.cs
                    SnackPrice = table.Column<decimal>(type: "decimal(6,2)", precision: 6, scale: 2, nullable: false),
========
                    SnackPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
>>>>>>>> origin/bryan:Migrations/20241223201827_CreateDB.cs
                    IsAvailable = table.Column<bool>(type: "bit", nullable: false),
                    SnackPhotoURL = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Snacks", x => x.SnackId);
                });

            migrationBuilder.CreateTable(
                name: "Seats",
                columns: table => new
                {
                    SeatId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HallId = table.Column<int>(type: "int", nullable: false),
                    SeatRow = table.Column<int>(type: "int", nullable: false),
                    SeatColumn = table.Column<int>(type: "int", nullable: false),
                    IsAvailable = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Seats", x => x.SeatId);
                    table.ForeignKey(
                        name: "FK_Seats_Halls_HallId",
                        column: x => x.HallId,
                        principalTable: "Halls",
                        principalColumn: "HallId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Movies",
                columns: table => new
                {
                    MovieId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Duration = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    MovieName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    MoviePoster = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    MovieBanner = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Price = table.Column<decimal>(type: "decimal(6,2)", precision: 6, scale: 2, nullable: false),
                    Trailer = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ReleaseDate = table.Column<DateOnly>(type: "date", nullable: false),
                    NumOfPurchase = table.Column<int>(type: "int", nullable: false),
                    MovieCategoryId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Movies", x => x.MovieId);
                    table.ForeignKey(
                        name: "FK_Movies_MovieCategories_MovieCategoryId",
                        column: x => x.MovieCategoryId,
                        principalTable: "MovieCategories",
                        principalColumn: "MovieCategoryId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Otps",
                columns: table => new
                {
                    ActivationId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PersonId = table.Column<int>(type: "int", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    OTP = table.Column<string>(type: "nvarchar(6)", maxLength: 6, nullable: false),
                    GeneratedTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ExpiryTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActivated = table.Column<bool>(type: "bit", nullable: false),
                    Purpose = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Otps", x => x.ActivationId);
                    table.ForeignKey(
                        name: "FK_Otps_Persons_PersonId",
                        column: x => x.PersonId,
                        principalTable: "Persons",
                        principalColumn: "PersonId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
<<<<<<<< HEAD:Migrations/20241223213610_createDB-v1.cs
                name: "Tickets",
                columns: table => new
                {
                    TicketId = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    SnackOrderId = table.Column<int>(type: "int", nullable: false),
                    PersonId = table.Column<int>(type: "int", nullable: false),
                    TicketPrice = table.Column<double>(type: "float(6)", precision: 6, scale: 2, nullable: false),
                    TotalPrice = table.Column<double>(type: "float(6)", precision: 6, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tickets", x => x.TicketId);
                    table.ForeignKey(
                        name: "FK_Tickets_Persons_PersonId",
                        column: x => x.PersonId,
                        principalTable: "Persons",
                        principalColumn: "PersonId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
========
>>>>>>>> origin/bryan:Migrations/20241223201827_CreateDB.cs
                name: "ShowTimes",
                columns: table => new
                {
                    ShowTimeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MovieId = table.Column<int>(type: "int", nullable: false),
                    HallId = table.Column<int>(type: "int", nullable: false),
                    ShowDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ShowTimeSpan = table.Column<TimeSpan>(type: "time", nullable: false),
                    SeatsAvailable = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ShowTimes", x => x.ShowTimeId);
                    table.ForeignKey(
                        name: "FK_ShowTimes_Halls_HallId",
                        column: x => x.HallId,
                        principalTable: "Halls",
                        principalColumn: "HallId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ShowTimes_Movies_MovieId",
                        column: x => x.MovieId,
                        principalTable: "Movies",
                        principalColumn: "MovieId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SeatReservations",
                columns: table => new
                {
                    ReservationId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SeatId = table.Column<int>(type: "int", nullable: false),
                    ShowTimeId = table.Column<int>(type: "int", nullable: false),
                    PersonId = table.Column<int>(type: "int", nullable: false),
                    ReservationDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SeatReservations", x => x.ReservationId);
                    table.ForeignKey(
                        name: "FK_SeatReservations_Persons_PersonId",
                        column: x => x.PersonId,
                        principalTable: "Persons",
                        principalColumn: "PersonId");
                    table.ForeignKey(
                        name: "FK_SeatReservations_Seats_SeatId",
                        column: x => x.SeatId,
                        principalTable: "Seats",
                        principalColumn: "SeatId");
                    table.ForeignKey(
                        name: "FK_SeatReservations_ShowTimes_ShowTimeId",
                        column: x => x.ShowTimeId,
                        principalTable: "ShowTimes",
                        principalColumn: "ShowTimeId");
                });

            migrationBuilder.CreateTable(
<<<<<<<< HEAD:Migrations/20241223213610_createDB-v1.cs
========
                name: "Tickets",
                columns: table => new
                {
                    TicketId = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    ShowTimeId = table.Column<int>(type: "int", nullable: false),
                    PersonId = table.Column<int>(type: "int", nullable: false),
                    TicketPrice = table.Column<double>(type: "float", nullable: false),
                    TotalPrice = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tickets", x => x.TicketId);
                    table.ForeignKey(
                        name: "FK_Tickets_ShowTimes_ShowTimeId",
                        column: x => x.ShowTimeId,
                        principalTable: "ShowTimes",
                        principalColumn: "ShowTimeId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
>>>>>>>> origin/bryan:Migrations/20241223201827_CreateDB.cs
                name: "SnackOrders",
                columns: table => new
                {
                    SnackOrderId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
<<<<<<<< HEAD:Migrations/20241223213610_createDB-v1.cs
                    ReservationId = table.Column<string>(type: "nvarchar(max)", nullable: true),
========
                    TicketId = table.Column<string>(type: "nvarchar(10)", nullable: true),
>>>>>>>> origin/bryan:Migrations/20241223201827_CreateDB.cs
                    Date = table.Column<DateOnly>(type: "date", nullable: false),
                    Paid = table.Column<bool>(type: "bit", nullable: false),
                    PersonId = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MemberEmail = table.Column<string>(type: "nvarchar(max)", nullable: false),
<<<<<<<< HEAD:Migrations/20241223213610_createDB-v1.cs
                    StripeSessionId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SeatReservationReservationId = table.Column<int>(type: "int", nullable: false),
                    TicketId = table.Column<string>(type: "nvarchar(10)", nullable: true)
========
                    StripeSessionId = table.Column<string>(type: "nvarchar(max)", nullable: true)
>>>>>>>> origin/bryan:Migrations/20241223201827_CreateDB.cs
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SnackOrders", x => x.SnackOrderId);
                    table.ForeignKey(
                        name: "FK_SnackOrders_Persons_PersonId",
                        column: x => x.PersonId,
                        principalTable: "Persons",
                        principalColumn: "PersonId",
<<<<<<<< HEAD:Migrations/20241223213610_createDB-v1.cs
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SnackOrders_SeatReservations_SeatReservationReservationId",
                        column: x => x.SeatReservationReservationId,
                        principalTable: "SeatReservations",
                        principalColumn: "ReservationId",
========
>>>>>>>> origin/bryan:Migrations/20241223201827_CreateDB.cs
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SnackOrders_Tickets_TicketId",
                        column: x => x.TicketId,
                        principalTable: "Tickets",
                        principalColumn: "TicketId");
                });

            migrationBuilder.CreateTable(
                name: "SnackItems",
                columns: table => new
                {
                    SnackItemId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SnackOrderId = table.Column<int>(type: "int", nullable: false),
                    SnackId = table.Column<string>(type: "nvarchar(450)", nullable: false),
<<<<<<<< HEAD:Migrations/20241223213610_createDB-v1.cs
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    totalprice = table.Column<decimal>(type: "decimal(6,2)", precision: 6, scale: 2, nullable: false)
========
                    Quantity = table.Column<int>(type: "int", nullable: false)
>>>>>>>> origin/bryan:Migrations/20241223201827_CreateDB.cs
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SnackItems", x => x.SnackItemId);
                    table.ForeignKey(
                        name: "FK_SnackItems_SnackOrders_SnackOrderId",
                        column: x => x.SnackOrderId,
                        principalTable: "SnackOrders",
                        principalColumn: "SnackOrderId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SnackItems_Snacks_SnackId",
                        column: x => x.SnackId,
                        principalTable: "Snacks",
                        principalColumn: "SnackId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Movies_MovieCategoryId",
                table: "Movies",
                column: "MovieCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Otps_PersonId",
                table: "Otps",
                column: "PersonId");

            migrationBuilder.CreateIndex(
                name: "IX_SeatReservations_PersonId",
                table: "SeatReservations",
                column: "PersonId");

            migrationBuilder.CreateIndex(
                name: "IX_SeatReservations_SeatId",
                table: "SeatReservations",
                column: "SeatId");

            migrationBuilder.CreateIndex(
                name: "IX_SeatReservations_ShowTimeId",
                table: "SeatReservations",
                column: "ShowTimeId");

            migrationBuilder.CreateIndex(
                name: "IX_Seats_HallId",
                table: "Seats",
                column: "HallId");

            migrationBuilder.CreateIndex(
                name: "IX_ShowTimes_HallId",
                table: "ShowTimes",
                column: "HallId");

            migrationBuilder.CreateIndex(
                name: "IX_ShowTimes_MovieId",
                table: "ShowTimes",
                column: "MovieId");

            migrationBuilder.CreateIndex(
                name: "IX_SnackItems_SnackId",
                table: "SnackItems",
                column: "SnackId");

            migrationBuilder.CreateIndex(
                name: "IX_SnackItems_SnackOrderId",
                table: "SnackItems",
                column: "SnackOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_SnackOrders_PersonId",
                table: "SnackOrders",
                column: "PersonId");

            migrationBuilder.CreateIndex(
<<<<<<<< HEAD:Migrations/20241223213610_createDB-v1.cs
                name: "IX_SnackOrders_SeatReservationReservationId",
                table: "SnackOrders",
                column: "SeatReservationReservationId");

            migrationBuilder.CreateIndex(
========
>>>>>>>> origin/bryan:Migrations/20241223201827_CreateDB.cs
                name: "IX_SnackOrders_TicketId",
                table: "SnackOrders",
                column: "TicketId");

            migrationBuilder.CreateIndex(
<<<<<<<< HEAD:Migrations/20241223213610_createDB-v1.cs
                name: "IX_Tickets_PersonId",
                table: "Tickets",
                column: "PersonId");
========
                name: "IX_Tickets_ShowTimeId",
                table: "Tickets",
                column: "ShowTimeId");
>>>>>>>> origin/bryan:Migrations/20241223201827_CreateDB.cs
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Otps");

            migrationBuilder.DropTable(
<<<<<<<< HEAD:Migrations/20241223213610_createDB-v1.cs
                name: "SnackItems");
========
                name: "SeatReservations");
>>>>>>>> origin/bryan:Migrations/20241223201827_CreateDB.cs

            migrationBuilder.DropTable(
                name: "SnackItems");

            migrationBuilder.DropTable(
                name: "Snacks");

            migrationBuilder.DropTable(
<<<<<<<< HEAD:Migrations/20241223213610_createDB-v1.cs
                name: "SeatReservations");

            migrationBuilder.DropTable(
                name: "Tickets");

            migrationBuilder.DropTable(
                name: "Seats");
========
                name: "SnackOrders");

            migrationBuilder.DropTable(
                name: "Snacks");

            migrationBuilder.DropTable(
                name: "Persons");
>>>>>>>> origin/bryan:Migrations/20241223201827_CreateDB.cs

            migrationBuilder.DropTable(
                name: "Tickets");

            migrationBuilder.DropTable(
                name: "ShowTimes");

            migrationBuilder.DropTable(
                name: "Persons");

            migrationBuilder.DropTable(
                name: "Halls");

            migrationBuilder.DropTable(
                name: "Movies");

            migrationBuilder.DropTable(
                name: "MovieCategories");
        }
    }
}
