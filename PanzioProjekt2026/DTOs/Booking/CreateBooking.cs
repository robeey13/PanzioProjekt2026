using System.ComponentModel.DataAnnotations;

namespace PanzioProjekt2026.DTOs.Booking;

public class CreateBooking
{
    [Required]
    public int GuestId { get; set; }

    [Required]
    public int RoomId { get; set; }

    [Required]
    public DateOnly CheckIn { get; set; }

    [Required]
    public DateOnly CheckOut { get; set; }

    [Range(1, int.MaxValue)]
    public int NumberOfGuests { get; set; }
}