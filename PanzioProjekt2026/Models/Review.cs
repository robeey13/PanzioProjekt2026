using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace PanzioProjekt2026.Models
{
    public class Review
    {
        public int Id { get; set; }

        [ConcurrencyCheck]
        public int Version { get; set; } = 1;

        public int BookingId { get; set; }

        [JsonIgnore]
        public Booking Booking { get; set; } = null!;

        [Range(1, 5)]
        public int Rating { get; set; }

        public string? Comment { get; set; }

        public DateTime CreatedAt { get; set; }

    }
}
