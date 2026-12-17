using PanzioProjekt2026.Models;
using Microsoft.EntityFrameworkCore;

namespace PanzioProjekt2026.Data
{
    public class PanzioDbContext(DbContextOptions<PanzioDbContext> options) : DbContext(options)
    {
        public DbSet<Guest> Guests { get; set; }
        public DbSet<Room> Rooms { get; set; }
        public DbSet<RoomType> RoomTypes { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Review> Reviews { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<RoomType>().HasData(
                    new { Id = 1, Name = "Egyágyas", Capacity = 2, PricePerNight = 45000m, Description = "Egy kanapé, ami kihúzható" },
                    new { Id = 2, Name = "Családi", Capacity = 4, PricePerNight = 60000m },
                    new { Id = 3, Name = "Apartman", Capacity = 10, PricePerNight = 150000m, Description = "Teljes lakás, két erkéllyel" }
                );

            modelBuilder.Entity<Room>().HasData(
                    new { Id = 1, Number = 101, Floor = 1, RoomTypeId = 1, IsActive = true },
                    new { Id = 2, Number = 201, Floor = 1, RoomTypeId = 1, IsActive = true },
                    new { Id = 3, Number = 301, Floor = 2, RoomTypeId = 2, IsActive = true },
                    new { Id = 4, Number = 306, Floor = 2, RoomTypeId = 2, IsActive = false },
                    new { Id = 5, Number = 745, Floor = 3, RoomTypeId = 3, IsActive = true },
                    new { Id = 6, Number = 234, Floor = 3, RoomTypeId = 3, IsActive = false },
                    new { Id = 7, Number = 864, Floor = 3, RoomTypeId = 3, IsActive = true },
                    new { Id = 8, Number = 122, Floor = 3, RoomTypeId = 3, IsActive = true }
                );

            modelBuilder.Entity<Guest>().HasData(
                    new {
                        Id = 1,
                        Version = 1,
                        Name = "Kiss János",
                        Email = "kiss.janos@example.com",
                        Phone = "36302222222",
                        RegisteredAt = new DateTime(2023, 2, 15)
                    },
                    new {
                        Id = 2,
                        Version = 1,
                        Name = "Nagy Anna",
                        Email = "nagy.anna@example.com",
                        Phone = "36303333333",
                        RegisteredAt = new DateTime(2023, 2, 20)
                    },
                    new
                    {
                        Id = 3,
                        Version = 1,
                        Name = "Tóth Péter",
                        Email = "toth.peter@example.com",
                        Phone = "36304444444",
                        RegisteredAt = new DateTime(2023, 2, 14)
                    },
                    new
                    {
                        Id = 4,
                        Version = 1,
                        Name = "Szabó Éva",
                        Email = "szabo.eva@example.com",
                        Phone = "36305555555",
                        RegisteredAt = new DateTime(2023, 2, 7)
                    },
                    new
                    {
                        Id = 5,
                        Version = 1,
                        Name = "Farkas László",
                        Email = "farkas.laszlo@example.com",
                        Phone = "36306666666",
                        RegisteredAt = new DateTime(2023, 2, 21)
                    }
                );

            modelBuilder.Entity<Booking>().HasData(
                    new { Id = 1,
                        Version = 1,
                        GuestId = 1, 
                        RoomId = 1, 
                        CheckIn = new DateOnly(2023, 3, 1), 
                        CheckOut = new DateOnly(2023, 3, 5),
                        NumberOfGuests = 2, 
                        Status = BookingStatus.CheckedOut, 
                        TotalPrice = 100000m, 
                        CreatedAt = new DateTime(2023, 2, 6) },
                    new
                    {
                        Id = 2,
                        Version = 1,
                        GuestId = 2,
                        RoomId = 5,
                        CheckIn = new DateOnly(2023, 4, 1),
                        CheckOut = new DateOnly(2023, 4, 5),
                        NumberOfGuests = 4,
                        Status = BookingStatus.CheckedOut,
                        TotalPrice = 150000m,
                        CreatedAt = new DateTime(2023, 1, 2)
                    },
                    new
                    {
                        Id = 3,
                        Version = 1,
                        GuestId = 3,
                        RoomId = 3,
                        CheckIn = new DateOnly(2023, 5, 1),
                        CheckOut = new DateOnly(2023, 5, 5),
                        NumberOfGuests = 2,
                        Status = BookingStatus.CheckedOut,
                        TotalPrice = 120000m,
                        CreatedAt = new DateTime(2023, 2, 10)
                    },
                    new
                    {
                        Id = 4,
                        Version = 1,
                        GuestId = 4,
                        RoomId = 7,
                        CheckIn = new DateOnly(2023, 6, 1),
                        CheckOut = new DateOnly(2023, 6, 5),
                        NumberOfGuests = 2,
                        Status = BookingStatus.CheckedOut,
                        TotalPrice = 200000m,
                        CreatedAt = new DateTime(2023, 3, 15)
                    },
                    new
                    {
                        Id = 5,
                        Version = 1,
                        GuestId = 5,
                        RoomId = 8,
                        CheckIn = new DateOnly(2023, 7, 1),
                        CheckOut = new DateOnly(2023, 7, 5),
                        NumberOfGuests = 2,
                        Status = BookingStatus.CheckedOut,
                        TotalPrice = 250000m,
                        CreatedAt = new DateTime(2023, 4, 20)
                    },
                    new
                    {
                        Id = 6,
                        Version = 1,
                        GuestId = 1,
                        RoomId = 2,
                        CheckIn = new DateOnly(2023, 8, 1),
                        CheckOut = new DateOnly(2023, 8, 5),
                        NumberOfGuests = 2,
                        Status = BookingStatus.CheckedOut,
                        TotalPrice = 300000m,
                        CreatedAt = new DateTime(2023, 5, 25)
                    },
                    new
                    {
                        Id = 7,
                        Version = 1,
                        GuestId = 2,
                        RoomId = 4,
                        CheckIn = new DateOnly(2023, 9, 1),
                        CheckOut = new DateOnly(2023, 9, 5),
                        NumberOfGuests = 2,
                        Status = BookingStatus.Confirmed,
                        TotalPrice = 350000m,
                        CreatedAt = new DateTime(2023, 6, 30)
                    },
                    new
                    {
                        Id = 8,
                        Version = 1,
                        GuestId = 3,
                        RoomId = 6,
                        CheckIn = new DateOnly(2023, 10, 1),
                        CheckOut = new DateOnly(2023, 10, 5),
                        NumberOfGuests = 2,
                        Status = BookingStatus.CheckedIn,
                        TotalPrice = 400000m,
                        CreatedAt = new DateTime(2023, 7, 5)
                    },
                    new
                    {
                        Id = 9,
                        Version = 1,
                        GuestId = 4,
                        RoomId = 8,
                        CheckIn = new DateOnly(2023, 11, 1),
                        CheckOut = new DateOnly(2023, 11, 5),
                        NumberOfGuests = 2,
                        Status = BookingStatus.CheckedOut,
                        TotalPrice = 450000m,
                        CreatedAt = new DateTime(2023, 8, 10)
                    },
                    new
                    {
                        Id = 10,
                        Version = 1,
                        GuestId = 5,
                        RoomId = 1,
                        CheckIn = new DateOnly(2023, 12, 1),
                        CheckOut = new DateOnly(2023, 12, 5),
                        NumberOfGuests = 2,
                        Status = BookingStatus.Pending,
                        TotalPrice = 500000m,
                        CreatedAt = new DateTime(2023, 9, 15)
                    },
                    new
                    {
                        Id = 11,
                        Version = 1,
                        GuestId = 5,
                        RoomId = 3,
                        CheckIn = new DateOnly(2024, 1, 1),
                        CheckOut = new DateOnly(2024, 1, 5),
                        NumberOfGuests = 2,
                        Status = BookingStatus.Cancelled,
                        TotalPrice = 180000m,
                        CreatedAt = new DateTime(2023, 10, 15)
                    }
                );

            modelBuilder.Entity<Review>().HasData(
                    new { Id = 1, Version = 1, BookingId = 1, Rating = 5, Comment = "Nagyon jó szállás!", CreatedAt = new DateTime(2023, 3, 6) },
                    new { Id = 2, Version = 1, BookingId = 2, Rating = 4, Comment = "Kényelmes ágy és tiszta fürdőszoba.", CreatedAt = new DateTime(2023, 3, 16) },
                    new { Id = 3, Version = 1, BookingId = 3, Rating = 5, Comment = "Csodálatos kilátás az erkélyről!", CreatedAt = new DateTime(2023, 4, 8) },
                    new { Id = 4, Version = 1, BookingId = 4, Rating = 3, Comment = "A szoba kicsit zajos volt.", CreatedAt = new DateTime(2023, 4, 21) },
                    new { Id = 5, Version = 1, BookingId = 5, Rating = 4, Comment = "Jó ár-érték arány.", CreatedAt = new DateTime(2023, 5, 11) },
                    new { Id = 6, Version = 1, BookingId = 6, Rating = 5, Comment = "Nagyon kényelmes ágy és tiszta szoba.", CreatedAt = new DateTime(2023, 5, 21) }
                );

            modelBuilder.Entity<Guest>()
                .Property(guest => guest.Email)
                .UseCollation("NOCASE");

            modelBuilder.Entity<Guest>()
                .HasIndex(guest => guest.Email)
                .IsUnique();


        }
    } 
}
