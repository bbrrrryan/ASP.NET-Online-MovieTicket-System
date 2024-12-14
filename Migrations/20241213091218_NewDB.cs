using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Demo.Migrations
{
    /// <inheritdoc />
    public partial class NewDB : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Movie_MovieCategory_MovieCategoryId",
                table: "Movie");

            migrationBuilder.DropForeignKey(
                name: "FK_Payment_Ticket_TicketId",
                table: "Payment");

            migrationBuilder.DropForeignKey(
                name: "FK_ShowTime_Hall_HallId",
                table: "ShowTime");

            migrationBuilder.DropForeignKey(
                name: "FK_ShowTime_Movie_MovieId",
                table: "ShowTime");

            migrationBuilder.DropForeignKey(
                name: "FK_Snack_SnackCategory_SnackCategoryId",
                table: "Snack");

            migrationBuilder.DropForeignKey(
                name: "FK_SnackOrder_Snack_SnackId",
                table: "SnackOrder");

            migrationBuilder.DropForeignKey(
                name: "FK_SnackOrder_Ticket_TicketId",
                table: "SnackOrder");

            migrationBuilder.DropForeignKey(
                name: "FK_Ticket_Person_PersonId",
                table: "Ticket");

            migrationBuilder.DropForeignKey(
                name: "FK_Ticket_ShowTime_ShowTimeId",
                table: "Ticket");

            migrationBuilder.DropTable(
                name: "Admin");

            migrationBuilder.DropTable(
                name: "Member");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Ticket",
                table: "Ticket");

            migrationBuilder.DropPrimaryKey(
                name: "PK_SnackOrder",
                table: "SnackOrder");

            migrationBuilder.DropPrimaryKey(
                name: "PK_SnackCategory",
                table: "SnackCategory");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Snack",
                table: "Snack");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ShowTime",
                table: "ShowTime");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Person",
                table: "Person");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Payment",
                table: "Payment");

            migrationBuilder.DropPrimaryKey(
                name: "PK_MovieCategory",
                table: "MovieCategory");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Movie",
                table: "Movie");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Hall",
                table: "Hall");

            migrationBuilder.RenameTable(
                name: "Ticket",
                newName: "Tickets");

            migrationBuilder.RenameTable(
                name: "SnackOrder",
                newName: "SnackOrders");

            migrationBuilder.RenameTable(
                name: "SnackCategory",
                newName: "SnackCategories");

            migrationBuilder.RenameTable(
                name: "Snack",
                newName: "Snacks");

            migrationBuilder.RenameTable(
                name: "ShowTime",
                newName: "ShowTimes");

            migrationBuilder.RenameTable(
                name: "Person",
                newName: "Persons");

            migrationBuilder.RenameTable(
                name: "Payment",
                newName: "Payments");

            migrationBuilder.RenameTable(
                name: "MovieCategory",
                newName: "MovieCategories");

            migrationBuilder.RenameTable(
                name: "Movie",
                newName: "Movies");

            migrationBuilder.RenameTable(
                name: "Hall",
                newName: "Halls");

            migrationBuilder.RenameIndex(
                name: "IX_Ticket_ShowTimeId",
                table: "Tickets",
                newName: "IX_Tickets_ShowTimeId");

            migrationBuilder.RenameIndex(
                name: "IX_Ticket_PersonId",
                table: "Tickets",
                newName: "IX_Tickets_PersonId");

            migrationBuilder.RenameIndex(
                name: "IX_SnackOrder_TicketId",
                table: "SnackOrders",
                newName: "IX_SnackOrders_TicketId");

            migrationBuilder.RenameIndex(
                name: "IX_SnackOrder_SnackId",
                table: "SnackOrders",
                newName: "IX_SnackOrders_SnackId");

            migrationBuilder.RenameColumn(
                name: "isAvailable",
                table: "Snacks",
                newName: "IsAvailable");

            migrationBuilder.RenameIndex(
                name: "IX_Snack_SnackCategoryId",
                table: "Snacks",
                newName: "IX_Snacks_SnackCategoryId");

            migrationBuilder.RenameColumn(
                name: "Showdate",
                table: "ShowTimes",
                newName: "ShowDate");

            migrationBuilder.RenameColumn(
                name: "Showtime",
                table: "ShowTimes",
                newName: "ShowTimeSpan");

            migrationBuilder.RenameIndex(
                name: "IX_ShowTime_MovieId",
                table: "ShowTimes",
                newName: "IX_ShowTimes_MovieId");

            migrationBuilder.RenameIndex(
                name: "IX_ShowTime_HallId",
                table: "ShowTimes",
                newName: "IX_ShowTimes_HallId");

            migrationBuilder.RenameIndex(
                name: "IX_Payment_TicketId",
                table: "Payments",
                newName: "IX_Payments_TicketId");

            migrationBuilder.RenameColumn(
                name: "MovieCategoryName",
                table: "MovieCategories",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "MovieTrailer",
                table: "Movies",
                newName: "Trailer");

            migrationBuilder.RenameColumn(
                name: "MovieDescription",
                table: "Movies",
                newName: "Description");

            migrationBuilder.RenameIndex(
                name: "IX_Movie_MovieCategoryId",
                table: "Movies",
                newName: "IX_Movies_MovieCategoryId");

            migrationBuilder.RenameColumn(
                name: "HallName",
                table: "Halls",
                newName: "Name");

            migrationBuilder.AlterColumn<string>(
                name: "SnackCategoryName",
                table: "SnackCategories",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<string>(
                name: "SnackPhotoURL",
                table: "Snacks",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<string>(
                name: "Password",
                table: "Persons",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AddColumn<int>(
                name: "AdminId",
                table: "Persons",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AdminPhotoURL",
                table: "Persons",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AdminRole",
                table: "Persons",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Discriminator",
                table: "Persons",
                type: "nvarchar(8)",
                maxLength: 8,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "MemberId",
                table: "Persons",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MemberPhotoURL",
                table: "Persons",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "MemberRegistrationDate",
                table: "Persons",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MembershipType",
                table: "Persons",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RoleDescription",
                table: "Persons",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Price",
                table: "Movies",
                type: "decimal(6,2)",
                precision: 6,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Tickets",
                table: "Tickets",
                column: "TicketId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_SnackOrders",
                table: "SnackOrders",
                column: "SnackOrderId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_SnackCategories",
                table: "SnackCategories",
                column: "SnackCategoryId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Snacks",
                table: "Snacks",
                column: "SnackId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ShowTimes",
                table: "ShowTimes",
                column: "ShowTimeId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Persons",
                table: "Persons",
                column: "PersonId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Payments",
                table: "Payments",
                column: "PaymentId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_MovieCategories",
                table: "MovieCategories",
                column: "MovieCategoryId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Movies",
                table: "Movies",
                column: "MovieId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Halls",
                table: "Halls",
                column: "HallId");

            migrationBuilder.AddForeignKey(
                name: "FK_Movies_MovieCategories_MovieCategoryId",
                table: "Movies",
                column: "MovieCategoryId",
                principalTable: "MovieCategories",
                principalColumn: "MovieCategoryId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Payments_Tickets_TicketId",
                table: "Payments",
                column: "TicketId",
                principalTable: "Tickets",
                principalColumn: "TicketId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ShowTimes_Halls_HallId",
                table: "ShowTimes",
                column: "HallId",
                principalTable: "Halls",
                principalColumn: "HallId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ShowTimes_Movies_MovieId",
                table: "ShowTimes",
                column: "MovieId",
                principalTable: "Movies",
                principalColumn: "MovieId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_SnackOrders_Snacks_SnackId",
                table: "SnackOrders",
                column: "SnackId",
                principalTable: "Snacks",
                principalColumn: "SnackId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_SnackOrders_Tickets_TicketId",
                table: "SnackOrders",
                column: "TicketId",
                principalTable: "Tickets",
                principalColumn: "TicketId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Snacks_SnackCategories_SnackCategoryId",
                table: "Snacks",
                column: "SnackCategoryId",
                principalTable: "SnackCategories",
                principalColumn: "SnackCategoryId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Tickets_Persons_PersonId",
                table: "Tickets",
                column: "PersonId",
                principalTable: "Persons",
                principalColumn: "PersonId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Tickets_ShowTimes_ShowTimeId",
                table: "Tickets",
                column: "ShowTimeId",
                principalTable: "ShowTimes",
                principalColumn: "ShowTimeId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Movies_MovieCategories_MovieCategoryId",
                table: "Movies");

            migrationBuilder.DropForeignKey(
                name: "FK_Payments_Tickets_TicketId",
                table: "Payments");

            migrationBuilder.DropForeignKey(
                name: "FK_ShowTimes_Halls_HallId",
                table: "ShowTimes");

            migrationBuilder.DropForeignKey(
                name: "FK_ShowTimes_Movies_MovieId",
                table: "ShowTimes");

            migrationBuilder.DropForeignKey(
                name: "FK_SnackOrders_Snacks_SnackId",
                table: "SnackOrders");

            migrationBuilder.DropForeignKey(
                name: "FK_SnackOrders_Tickets_TicketId",
                table: "SnackOrders");

            migrationBuilder.DropForeignKey(
                name: "FK_Snacks_SnackCategories_SnackCategoryId",
                table: "Snacks");

            migrationBuilder.DropForeignKey(
                name: "FK_Tickets_Persons_PersonId",
                table: "Tickets");

            migrationBuilder.DropForeignKey(
                name: "FK_Tickets_ShowTimes_ShowTimeId",
                table: "Tickets");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Tickets",
                table: "Tickets");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Snacks",
                table: "Snacks");

            migrationBuilder.DropPrimaryKey(
                name: "PK_SnackOrders",
                table: "SnackOrders");

            migrationBuilder.DropPrimaryKey(
                name: "PK_SnackCategories",
                table: "SnackCategories");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ShowTimes",
                table: "ShowTimes");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Persons",
                table: "Persons");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Payments",
                table: "Payments");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Movies",
                table: "Movies");

            migrationBuilder.DropPrimaryKey(
                name: "PK_MovieCategories",
                table: "MovieCategories");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Halls",
                table: "Halls");

            migrationBuilder.DropColumn(
                name: "SnackPhotoURL",
                table: "Snacks");

            migrationBuilder.DropColumn(
                name: "AdminId",
                table: "Persons");

            migrationBuilder.DropColumn(
                name: "AdminPhotoURL",
                table: "Persons");

            migrationBuilder.DropColumn(
                name: "AdminRole",
                table: "Persons");

            migrationBuilder.DropColumn(
                name: "Discriminator",
                table: "Persons");

            migrationBuilder.DropColumn(
                name: "MemberId",
                table: "Persons");

            migrationBuilder.DropColumn(
                name: "MemberPhotoURL",
                table: "Persons");

            migrationBuilder.DropColumn(
                name: "MemberRegistrationDate",
                table: "Persons");

            migrationBuilder.DropColumn(
                name: "MembershipType",
                table: "Persons");

            migrationBuilder.DropColumn(
                name: "RoleDescription",
                table: "Persons");

            migrationBuilder.DropColumn(
                name: "Price",
                table: "Movies");

            migrationBuilder.RenameTable(
                name: "Tickets",
                newName: "Ticket");

            migrationBuilder.RenameTable(
                name: "Snacks",
                newName: "Snack");

            migrationBuilder.RenameTable(
                name: "SnackOrders",
                newName: "SnackOrder");

            migrationBuilder.RenameTable(
                name: "SnackCategories",
                newName: "SnackCategory");

            migrationBuilder.RenameTable(
                name: "ShowTimes",
                newName: "ShowTime");

            migrationBuilder.RenameTable(
                name: "Persons",
                newName: "Person");

            migrationBuilder.RenameTable(
                name: "Payments",
                newName: "Payment");

            migrationBuilder.RenameTable(
                name: "Movies",
                newName: "Movie");

            migrationBuilder.RenameTable(
                name: "MovieCategories",
                newName: "MovieCategory");

            migrationBuilder.RenameTable(
                name: "Halls",
                newName: "Hall");

            migrationBuilder.RenameIndex(
                name: "IX_Tickets_ShowTimeId",
                table: "Ticket",
                newName: "IX_Ticket_ShowTimeId");

            migrationBuilder.RenameIndex(
                name: "IX_Tickets_PersonId",
                table: "Ticket",
                newName: "IX_Ticket_PersonId");

            migrationBuilder.RenameColumn(
                name: "IsAvailable",
                table: "Snack",
                newName: "isAvailable");

            migrationBuilder.RenameIndex(
                name: "IX_Snacks_SnackCategoryId",
                table: "Snack",
                newName: "IX_Snack_SnackCategoryId");

            migrationBuilder.RenameIndex(
                name: "IX_SnackOrders_TicketId",
                table: "SnackOrder",
                newName: "IX_SnackOrder_TicketId");

            migrationBuilder.RenameIndex(
                name: "IX_SnackOrders_SnackId",
                table: "SnackOrder",
                newName: "IX_SnackOrder_SnackId");

            migrationBuilder.RenameColumn(
                name: "ShowDate",
                table: "ShowTime",
                newName: "Showdate");

            migrationBuilder.RenameColumn(
                name: "ShowTimeSpan",
                table: "ShowTime",
                newName: "Showtime");

            migrationBuilder.RenameIndex(
                name: "IX_ShowTimes_MovieId",
                table: "ShowTime",
                newName: "IX_ShowTime_MovieId");

            migrationBuilder.RenameIndex(
                name: "IX_ShowTimes_HallId",
                table: "ShowTime",
                newName: "IX_ShowTime_HallId");

            migrationBuilder.RenameIndex(
                name: "IX_Payments_TicketId",
                table: "Payment",
                newName: "IX_Payment_TicketId");

            migrationBuilder.RenameColumn(
                name: "Trailer",
                table: "Movie",
                newName: "MovieTrailer");

            migrationBuilder.RenameColumn(
                name: "Description",
                table: "Movie",
                newName: "MovieDescription");

            migrationBuilder.RenameIndex(
                name: "IX_Movies_MovieCategoryId",
                table: "Movie",
                newName: "IX_Movie_MovieCategoryId");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "MovieCategory",
                newName: "MovieCategoryName");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "Hall",
                newName: "HallName");

            migrationBuilder.AlterColumn<string>(
                name: "SnackCategoryName",
                table: "SnackCategory",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "Password",
                table: "Person",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(256)",
                oldMaxLength: 256);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Ticket",
                table: "Ticket",
                column: "TicketId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Snack",
                table: "Snack",
                column: "SnackId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_SnackOrder",
                table: "SnackOrder",
                column: "SnackOrderId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_SnackCategory",
                table: "SnackCategory",
                column: "SnackCategoryId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ShowTime",
                table: "ShowTime",
                column: "ShowTimeId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Person",
                table: "Person",
                column: "PersonId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Payment",
                table: "Payment",
                column: "PaymentId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Movie",
                table: "Movie",
                column: "MovieId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_MovieCategory",
                table: "MovieCategory",
                column: "MovieCategoryId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Hall",
                table: "Hall",
                column: "HallId");

            migrationBuilder.CreateTable(
                name: "Admin",
                columns: table => new
                {
                    AdminId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PersonId = table.Column<int>(type: "int", nullable: false),
                    AdminRole = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    RoleDescription = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Admin", x => x.AdminId);
                    table.ForeignKey(
                        name: "FK_Admin_Person_PersonId",
                        column: x => x.PersonId,
                        principalTable: "Person",
                        principalColumn: "PersonId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Member",
                columns: table => new
                {
                    MemberId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PersonId = table.Column<int>(type: "int", nullable: false),
                    MemberRegistrationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    MembershipType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Member", x => x.MemberId);
                    table.ForeignKey(
                        name: "FK_Member_Person_PersonId",
                        column: x => x.PersonId,
                        principalTable: "Person",
                        principalColumn: "PersonId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Admin_PersonId",
                table: "Admin",
                column: "PersonId");

            migrationBuilder.CreateIndex(
                name: "IX_Member_PersonId",
                table: "Member",
                column: "PersonId");

            migrationBuilder.AddForeignKey(
                name: "FK_Movie_MovieCategory_MovieCategoryId",
                table: "Movie",
                column: "MovieCategoryId",
                principalTable: "MovieCategory",
                principalColumn: "MovieCategoryId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Payment_Ticket_TicketId",
                table: "Payment",
                column: "TicketId",
                principalTable: "Ticket",
                principalColumn: "TicketId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ShowTime_Hall_HallId",
                table: "ShowTime",
                column: "HallId",
                principalTable: "Hall",
                principalColumn: "HallId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ShowTime_Movie_MovieId",
                table: "ShowTime",
                column: "MovieId",
                principalTable: "Movie",
                principalColumn: "MovieId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Snack_SnackCategory_SnackCategoryId",
                table: "Snack",
                column: "SnackCategoryId",
                principalTable: "SnackCategory",
                principalColumn: "SnackCategoryId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_SnackOrder_Snack_SnackId",
                table: "SnackOrder",
                column: "SnackId",
                principalTable: "Snack",
                principalColumn: "SnackId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_SnackOrder_Ticket_TicketId",
                table: "SnackOrder",
                column: "TicketId",
                principalTable: "Ticket",
                principalColumn: "TicketId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Ticket_Person_PersonId",
                table: "Ticket",
                column: "PersonId",
                principalTable: "Person",
                principalColumn: "PersonId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Ticket_ShowTime_ShowTimeId",
                table: "Ticket",
                column: "ShowTimeId",
                principalTable: "ShowTime",
                principalColumn: "ShowTimeId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
