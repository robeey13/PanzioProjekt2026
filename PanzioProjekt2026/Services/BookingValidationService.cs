using System.Net;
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
    string? ValidateBookingDeletion(BookingStatus status);
    (HttpStatusCode? StatusCode, string? Error) ValidateStatusTransition(
        Booking booking,
        BookingStatus? newStatus);
    Task<(HttpStatusCode? StatusCode, string? Error, Room? Room)> ValidateCreateBookingAsync(CreateBooking request);
    Task<(HttpStatusCode? StatusCode, string? Error, Booking? Booking)> ValidateUpdateBookingAsync(
        int bookingId,
        UpdateBooking request);
}

public class BookingValidationService(PanzioDbContext context) : IBookingValidationService
{
    #region Shared validation

    public string? ValidateDateRange(DateOnly? dateFrom, DateOnly? dateTo)
    {
        return dateFrom.HasValue && dateTo.HasValue && dateFrom > dateTo
            ? "dateFrom must be on or before dateTo."
            : null;
    }

    public string? ValidateStayDates(DateOnly checkIn, DateOnly checkOut)
    {
        if (checkIn == default || checkOut == default)
        {
            return "Check-in and check-out dates are required.";
        }

        return checkOut <= checkIn
            ? "Check-out date must be after check-in date."
            : null;
    }

    public string? ValidateGuestCount(int numberOfGuests, int capacity)
    {
        if (numberOfGuests < 1)
        {
            return "The number of guests must be at least one.";
        }

        return numberOfGuests > capacity
            ? "The number of guests exceeds the room capacity."
            : null;
    }

    #endregion

    #region Create booking validation

    public async Task<(HttpStatusCode? StatusCode, string? Error, Room? Room)> ValidateCreateBookingAsync(
        CreateBooking request)
    {
        if (ValidateStayDates(request.CheckIn, request.CheckOut) is { } dateError)
        {
            return (HttpStatusCode.BadRequest, dateError, null);
        }

        if (request.CheckIn < DateOnly.FromDateTime(DateTime.UtcNow))
        {
            return (HttpStatusCode.UnprocessableEntity, "Check-in date cannot be in the past.", null);
        }

        var guestExists = await context.Guests.AnyAsync(g => g.Id == request.GuestId);
        if (!guestExists)
        {
            return (HttpStatusCode.NotFound, "Guest not found.", null);
        }

        var roomType = await context.RoomTypes
            .FirstOrDefaultAsync(type => type.Id == request.RoomTypeId);
        if (roomType == null)
        {
            return (HttpStatusCode.NotFound, "Room type not found.", null);
        }

        if (ValidateGuestCount(request.NumberOfGuests, roomType.Capacity) is { } guestCountError)
        {
            return (HttpStatusCode.UnprocessableEntity, guestCountError, null);
        }

        var room = await context.Rooms
            .Include(r => r.RoomType)
            .Where(r => r.RoomTypeId == request.RoomTypeId && r.IsActive)
            .Where(r => !context.Bookings.Any(booking =>
                booking.RoomId == r.Id &&
                booking.Status != BookingStatus.Cancelled &&
                request.CheckIn < booking.CheckOut &&
                request.CheckOut > booking.CheckIn))
            .OrderBy(r => r.Id)
            .FirstOrDefaultAsync();

        if (room == null)
        {
            return (HttpStatusCode.Conflict, "No available room of the requested type for this date range.", null);
        }

        return (null, null, room);
    }

    #endregion

    #region Update booking validation

    public async Task<(HttpStatusCode? StatusCode, string? Error, Booking? Booking)> ValidateUpdateBookingAsync(
        int bookingId,
        UpdateBooking request)
    {
        var booking = await context.Bookings
            .Include(b => b.Room)
            .ThenInclude(r => r.RoomType)
            .FirstOrDefaultAsync(b => b.Id == bookingId);

        if (booking == null)
        {
            return (HttpStatusCode.NotFound, "Booking not found.", null);
        }

        if (ValidateStayDates(request.CheckIn, request.CheckOut) is { } dateError)
        {
            return (HttpStatusCode.BadRequest, dateError, null);
        }

        if (booking.Status is not (BookingStatus.Pending or BookingStatus.Confirmed))
        {
            return (HttpStatusCode.UnprocessableEntity, "Only pending or confirmed bookings can be edited.", null);
        }

        if (request.CheckIn < DateOnly.FromDateTime(DateTime.UtcNow))
        {
            return (HttpStatusCode.UnprocessableEntity, "Check-in date cannot be in the past.", null);
        }

        if (ValidateGuestCount(request.NumberOfGuests, booking.Room.RoomType.Capacity) is { } guestCountError)
        {
            return (HttpStatusCode.UnprocessableEntity, guestCountError, null);
        }

        var overlapsExistingBooking = await context.Bookings.AnyAsync(other =>
            other.Id != bookingId &&
            other.RoomId == booking.RoomId &&
            other.Status != BookingStatus.Cancelled &&
            request.CheckIn < other.CheckOut &&
            request.CheckOut > other.CheckIn);
        if (overlapsExistingBooking)
        {
            return (HttpStatusCode.Conflict, "The room is already booked for part of this date range.", null);
        }

        return (null, null, booking);
    }

    #endregion

    #region Booking status and deletion validation

    public string? ValidateBookingDeletion(BookingStatus status)
    {
        return status is BookingStatus.Pending or BookingStatus.Cancelled
            ? null
            : $"A booking with status '{status}' cannot be deleted. Cancel confirmed bookings instead.";
    }

    public (HttpStatusCode? StatusCode, string? Error) ValidateStatusTransition(
        Booking booking,
        BookingStatus? newStatus)
    {
        if (!newStatus.HasValue)
        {
            return (HttpStatusCode.BadRequest, "Status is required.");
        }

        if (!Enum.IsDefined(newStatus.Value))
        {
            return (HttpStatusCode.BadRequest, "Invalid booking status.");
        }

        var status = newStatus.Value;
        var transitionAllowed = booking.Status switch
        {
            BookingStatus.Pending => status is BookingStatus.Confirmed or BookingStatus.Cancelled,
            BookingStatus.Confirmed => status is BookingStatus.CheckedIn or BookingStatus.Cancelled,
            BookingStatus.CheckedIn => status == BookingStatus.CheckedOut,
            _ => false
        };

        if (!transitionAllowed)
        {
            return (HttpStatusCode.UnprocessableEntity,
                $"A booking cannot transition from '{booking.Status}' to '{status}'.");
        }

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        if (status == BookingStatus.Cancelled && today >= booking.CheckIn)
        {
            return (HttpStatusCode.UnprocessableEntity, "A booking can only be cancelled before its check-in date.");
        }

        if (status == BookingStatus.CheckedIn && (today < booking.CheckIn || today >= booking.CheckOut))
        {
            return (HttpStatusCode.UnprocessableEntity, "A booking can only be checked in during its stay dates.");
        }

        if (status == BookingStatus.CheckedOut && today < booking.CheckOut)
        {
            return (HttpStatusCode.UnprocessableEntity, "A booking cannot be checked out before its check-out date.");
        }

        return (null, null);
    }

    #endregion
}
