using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PanzioProjekt2026.Migrations
{
    /// <inheritdoc />
    public partial class AddInitialData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Guests",
                columns: new[] { "Id", "Email", "Name", "Phone", "RegisteredAt" },
                values: new object[,]
                {
                    { 1, "kiss.janos@example.com", "Kiss János", "36302222222", new DateTime(2023, 2, 15, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 2, "nagy.anna@example.com", "Nagy Anna", "36303333333", new DateTime(2023, 2, 20, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 3, "toth.peter@example.com", "Tóth Péter", "36304444444", new DateTime(2023, 2, 14, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 4, "szabo.eva@example.com", "Szabó Éva", "36305555555", new DateTime(2023, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 5, "farkas.laszlo@example.com", "Farkas László", "36306666666", new DateTime(2023, 2, 21, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                table: "RoomTypes",
                columns: new[] { "Id", "Capacity", "Description", "Name", "PricePerNight" },
                values: new object[,]
                {
                    { 1, 2, "Egy kanapé, ami kihúzható", "Egyágyas", 45000m },
                    { 2, 4, null, "Családi", 60000m },
                    { 3, 10, "Teljes lakás, két erkéllyel", "Apartman", 150000m }
                });

            migrationBuilder.InsertData(
                table: "Rooms",
                columns: new[] { "Id", "Floor", "IsActive", "Number", "RoomTypeId" },
                values: new object[,]
                {
                    { 1, 1, true, 101, 1 },
                    { 2, 1, true, 201, 1 },
                    { 3, 2, true, 301, 2 },
                    { 4, 2, false, 306, 2 },
                    { 5, 3, true, 745, 3 },
                    { 6, 3, false, 234, 3 },
                    { 7, 3, true, 864, 3 },
                    { 8, 3, true, 122, 3 }
                });

            migrationBuilder.InsertData(
                table: "Bookings",
                columns: new[] { "Id", "CheckIn", "CheckOut", "CreatedAt", "GuestId", "NumberOfGuests", "RoomId", "Status", "TotalPrice" },
                values: new object[,]
                {
                    { 1, new DateOnly(2023, 3, 1), new DateOnly(2023, 3, 5), new DateTime(2023, 2, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 2, 1, 3, 100000m },
                    { 2, new DateOnly(2023, 4, 1), new DateOnly(2023, 4, 5), new DateTime(2023, 1, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 4, 5, 2, 150000m },
                    { 3, new DateOnly(2023, 5, 1), new DateOnly(2023, 5, 5), new DateTime(2023, 2, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 2, 3, 1, 120000m },
                    { 4, new DateOnly(2023, 6, 1), new DateOnly(2023, 6, 5), new DateTime(2023, 3, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 2, 7, 0, 200000m },
                    { 5, new DateOnly(2023, 7, 1), new DateOnly(2023, 7, 5), new DateTime(2023, 4, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 2, 8, 4, 250000m },
                    { 6, new DateOnly(2023, 8, 1), new DateOnly(2023, 8, 5), new DateTime(2023, 5, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 2, 2, 0, 300000m },
                    { 7, new DateOnly(2023, 9, 1), new DateOnly(2023, 9, 5), new DateTime(2023, 6, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 2, 4, 1, 350000m },
                    { 8, new DateOnly(2023, 10, 1), new DateOnly(2023, 10, 5), new DateTime(2023, 7, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 2, 6, 2, 400000m },
                    { 9, new DateOnly(2023, 11, 1), new DateOnly(2023, 11, 5), new DateTime(2023, 8, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 2, 8, 3, 450000m },
                    { 10, new DateOnly(2023, 12, 1), new DateOnly(2023, 12, 5), new DateTime(2023, 9, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 2, 1, 4, 500000m }
                });

            migrationBuilder.InsertData(
                table: "Reviews",
                columns: new[] { "Id", "BookingId", "Comment", "CreatedAt", "Rating" },
                values: new object[,]
                {
                    { 1, 1, "Nagyon jó szállás!", new DateTime(2023, 3, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), 5 },
                    { 2, 2, "Kényelmes ágy és tiszta fürdőszoba.", new DateTime(2023, 3, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), 4 },
                    { 3, 3, "Csodálatos kilátás az erkélyről!", new DateTime(2023, 4, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 5 },
                    { 4, 4, "A szoba kicsit zajos volt.", new DateTime(2023, 4, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), 3 },
                    { 5, 5, "Jó ár-érték arány.", new DateTime(2023, 5, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), 4 },
                    { 6, 6, "Nagyon kényelmes ágy és tiszta szoba.", new DateTime(2023, 5, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), 5 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Reviews",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Reviews",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Reviews",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Reviews",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Reviews",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Reviews",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Guests",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Guests",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Guests",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Guests",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Guests",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "RoomTypes",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "RoomTypes",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "RoomTypes",
                keyColumn: "Id",
                keyValue: 3);
        }
    }
}
