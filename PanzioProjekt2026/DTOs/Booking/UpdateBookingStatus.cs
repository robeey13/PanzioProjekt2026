using System.ComponentModel.DataAnnotations;
using PanzioProjekt2026.Models;

namespace PanzioProjekt2026.DTOs.Booking;

public class UpdateBookingStatusRequest
{
    [Required]
    public BookingStatus? Status { get; set; }

    [Range(1, int.MaxValue)]
    public int Version { get; set; }
}