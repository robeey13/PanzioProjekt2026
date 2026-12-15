using Microsoft.EntityFrameworkCore;
using PanzioProjekt2026.Data;
using PanzioProjekt2026.DTOs.Booking;
using PanzioProjekt2026.Models;

namespace PanzioProjekt2026.Services;

public interface IBookingValidationService
{
    string? ValidateDateRange(DateOnly? dateFrom, DateOnly? dateTo);
    string? ValidateStayDates(DateOnly checkIn, DateOnly checkOut);
    string? ValidateGuestCount(int numberOfGuests, int capacity);
    bool IsValidStatus(BookingStatus status);
    Task<(string? Error, Room? Room)> ValidateCreateBookingAsync(CreateBooking request);
}

public class BookingValidationService(PanzioDbContext context) : IBookingValidationService
{
    public string? ValidateDateRange(DateOnly? dateFrom, DateOnly? dateTo)
    {
        if (dateFrom.HasValue && dateTo.HasValue && dateFrom > dateTo)
        {
            return "dateFrom must be on or before dateTo.";
        }

        return null;
    }

    public string? ValidateStayDates(DateOnly checkIn, DateOnly checkOut)
    {
        return checkOut <= checkIn
            ? "Check-out date must be after check-in date."
            : null;
    }

    public string? ValidateGuestCount(int numberOfGuests, int capacity)
    {
        return numberOfGuests > capacity
            ? "The number of guests exceeds the room capacity."
            : null;
    }

    public bool IsValidStatus(BookingStatus status) => Enum.IsDefined(status);

    public async Task<(string? Error, Room? Room)> ValidateCreateBookingAsync(CreateBooking request)
    {
        if (ValidateStayDates(request.CheckIn, request.CheckOut) is { } dateError)
        {
            return (dateError, null);
        }

        var guestExists = await context.Guests.AnyAsync(g => g.Id == request.GuestId);
        if (!guestExists)
        {
            return ("Guest not found.", null);
        }

        var room = await context.Rooms
            .Include(r => r.RoomType)
            .FirstOrDefaultAsync(r => r.Id == request.RoomId);

        if (room == null)
        {
            return ("Room not found.", null);
        }

        if (!room.IsActive)
        {
            return ("Room is not active.", null);
        }

        if (ValidateGuestCount(request.NumberOfGuests, room.RoomType.Capacity) is { } guestCountError)
        {
            return (guestCountError, null);
        }

        return (null, room);
    }
}
