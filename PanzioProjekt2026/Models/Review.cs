using System.ComponentModel.DataAnnotations;

namespace PanzioProjekt2026.Models
{
    public class Review
    {
        public int Id { get; set; }

        public int BookingId { get; set; }

        public Booking Booking { get; set; } = null!;

        [Range(1, 5)]
        public int Rating { get; set; }

        public string? Comment { get; set; }

        public DateTime CreatedAt { get; set; }

    }
}
