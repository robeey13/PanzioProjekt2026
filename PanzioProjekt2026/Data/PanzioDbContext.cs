using PanzioProjekt2026.Models;
using Microsoft.EntityFrameworkCore;

namespace PanzioProjekt2026.Data
{
    public class PanzioDbContext (DbContextOptions<PanzioDbContext> options) : DbContext(options)
    {
        public DbSet<Guest> Guests { get; set; }
        public DbSet<Room> Rooms { get; set; }
        public DbSet<RoomType> RoomTypes { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Review> Reviews { get; set; }

    }
}
