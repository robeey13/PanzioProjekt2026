using Microsoft.AspNetCore.Mvc.ViewEngines;
using System.ComponentModel.DataAnnotations;

namespace PanzioProjekt2026.Models
{
    public class Booking
    {
        public int Id { get; set; }

        [ConcurrencyCheck]
        public int Version { get; set; } = 1;

        public int GuestId { get; set; }

        public Guest Guest { get; set; } = null!;

        public int RoomId { get; set; }

        public Room Room { get; set; } = null!;

        public DateOnly CheckIn { get; set; }

        public DateOnly CheckOut { get; set; }

        [Range(1, int.MaxValue)]
        public int NumberOfGuests { get; set; }

        public BookingStatus Status { get; set; } = BookingStatus.Pending;

        public decimal TotalPrice { get; set; }

        public DateTime CreatedAt { get; set; }

        public Review? Review { get; set; }
    }
}
