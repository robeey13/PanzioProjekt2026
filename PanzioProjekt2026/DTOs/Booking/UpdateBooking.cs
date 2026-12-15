namespace PanzioProjekt2026.DTOs.Booking;

public class UpdateBooking
{
    public DateOnly CheckIn { get; set; }

    public DateOnly CheckOut { get; set; }

    public int NumberOfGuests { get; set; }
}