using System.ComponentModel.DataAnnotations;

namespace PanzioProjekt2026.DTOs.Booking;

public class CreateBooking
{
    public int GuestId { get; set; }

    [Range(1, int.MaxValue)]
    public int RoomTypeId { get; set; }
    
    [Required]
    public DateOnly CheckIn { get; set; }   

    [Required]
    public DateOnly CheckOut { get; set; }

    public int NumberOfGuests { get; set; }
}