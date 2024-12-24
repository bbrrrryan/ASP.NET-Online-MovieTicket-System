using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Demo.Migrations
{
    /// <inheritdoc />
    public partial class createseatsdb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SeatReservations_Persons_PersonId",
                table: "SeatReservations");

            migrationBuilder.DropForeignKey(
                name: "FK_SeatReservations_Seats_SeatId",
                table: "SeatReservations");

            migrationBuilder.DropForeignKey(
                name: "FK_SeatReservations_ShowTimes_ShowTimeId",
                table: "SeatReservations");

            migrationBuilder.DropForeignKey(
                name: "FK_Seats_Halls_HallId",
                table: "Seats");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Seats",
                table: "Seats");

            migrationBuilder.DropPrimaryKey(
                name: "PK_SeatReservations",
                table: "SeatReservations");

            migrationBuilder.DropColumn(
                name: "SeatNumber",
                table: "Seats");

            migrationBuilder.RenameTable(
                name: "Seats",
                newName: "Seat");

            migrationBuilder.RenameTable(
                name: "SeatReservations",
                newName: "SeatReservation");

            migrationBuilder.RenameIndex(
                name: "IX_Seats_HallId",
                table: "Seat",
                newName: "IX_Seat_HallId");

            migrationBuilder.RenameIndex(
                name: "IX_SeatReservations_ShowTimeId",
                table: "SeatReservation",
                newName: "IX_SeatReservation_ShowTimeId");

            migrationBuilder.RenameIndex(
                name: "IX_SeatReservations_SeatId",
                table: "SeatReservation",
                newName: "IX_SeatReservation_SeatId");

            migrationBuilder.RenameIndex(
                name: "IX_SeatReservations_PersonId",
                table: "SeatReservation",
                newName: "IX_SeatReservation_PersonId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Seat",
                table: "Seat",
                column: "SeatId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_SeatReservation",
                table: "SeatReservation",
                column: "ReservationId");

            migrationBuilder.AddForeignKey(
                name: "FK_Seat_Halls_HallId",
                table: "Seat",
                column: "HallId",
                principalTable: "Halls",
                principalColumn: "HallId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_SeatReservation_Persons_PersonId",
                table: "SeatReservation",
                column: "PersonId",
                principalTable: "Persons",
                principalColumn: "PersonId");

            migrationBuilder.AddForeignKey(
                name: "FK_SeatReservation_Seat_SeatId",
                table: "SeatReservation",
                column: "SeatId",
                principalTable: "Seat",
                principalColumn: "SeatId");

            migrationBuilder.AddForeignKey(
                name: "FK_SeatReservation_ShowTimes_ShowTimeId",
                table: "SeatReservation",
                column: "ShowTimeId",
                principalTable: "ShowTimes",
                principalColumn: "ShowTimeId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Seat_Halls_HallId",
                table: "Seat");

            migrationBuilder.DropForeignKey(
                name: "FK_SeatReservation_Persons_PersonId",
                table: "SeatReservation");

            migrationBuilder.DropForeignKey(
                name: "FK_SeatReservation_Seat_SeatId",
                table: "SeatReservation");

            migrationBuilder.DropForeignKey(
                name: "FK_SeatReservation_ShowTimes_ShowTimeId",
                table: "SeatReservation");

            migrationBuilder.DropPrimaryKey(
                name: "PK_SeatReservation",
                table: "SeatReservation");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Seat",
                table: "Seat");

            migrationBuilder.RenameTable(
                name: "SeatReservation",
                newName: "SeatReservations");

            migrationBuilder.RenameTable(
                name: "Seat",
                newName: "Seats");

            migrationBuilder.RenameIndex(
                name: "IX_SeatReservation_ShowTimeId",
                table: "SeatReservations",
                newName: "IX_SeatReservations_ShowTimeId");

            migrationBuilder.RenameIndex(
                name: "IX_SeatReservation_SeatId",
                table: "SeatReservations",
                newName: "IX_SeatReservations_SeatId");

            migrationBuilder.RenameIndex(
                name: "IX_SeatReservation_PersonId",
                table: "SeatReservations",
                newName: "IX_SeatReservations_PersonId");

            migrationBuilder.RenameIndex(
                name: "IX_Seat_HallId",
                table: "Seats",
                newName: "IX_Seats_HallId");

            migrationBuilder.AddColumn<string>(
                name: "SeatNumber",
                table: "Seats",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddPrimaryKey(
                name: "PK_SeatReservations",
                table: "SeatReservations",
                column: "ReservationId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Seats",
                table: "Seats",
                column: "SeatId");

            migrationBuilder.AddForeignKey(
                name: "FK_SeatReservations_Persons_PersonId",
                table: "SeatReservations",
                column: "PersonId",
                principalTable: "Persons",
                principalColumn: "PersonId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_SeatReservations_Seats_SeatId",
                table: "SeatReservations",
                column: "SeatId",
                principalTable: "Seats",
                principalColumn: "SeatId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_SeatReservations_ShowTimes_ShowTimeId",
                table: "SeatReservations",
                column: "ShowTimeId",
                principalTable: "ShowTimes",
                principalColumn: "ShowTimeId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Seats_Halls_HallId",
                table: "Seats",
                column: "HallId",
                principalTable: "Halls",
                principalColumn: "HallId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
