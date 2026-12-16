using System.Net;
using Microsoft.EntityFrameworkCore;
using PanzioProjekt2026.Data;
using PanzioProjekt2026.DTOs.Guests;
using PanzioProjekt2026.Models;

namespace PanzioProjekt2026.Services;

public interface IGuestValidationService
{
    Task<(HttpStatusCode? StatusCode, string? Error)> ValidateCreateGuestAsync(CreateGuestDto request);
    Task<(HttpStatusCode? StatusCode, string? Error, Guest? Guest)> ValidateUpdateGuestAsync(
        int guestId,
        UpdateGuestDto request);
    Task<(HttpStatusCode? StatusCode, string? Error, Guest? Guest)> ValidateGuestDeletionAsync(int guestId);
}

public class GuestValidationService(PanzioDbContext context) : IGuestValidationService
{
    public async Task<(HttpStatusCode? StatusCode, string? Error)> ValidateCreateGuestAsync(CreateGuestDto request)
    {
        var emailAlreadyExists = await context.Guests
            .AnyAsync(guest => guest.Email.ToLower() == request.Email.ToLower());

        return emailAlreadyExists
            ? (HttpStatusCode.Conflict, "A guest with this email address already exists.")
            : (null, null);
    }

    public async Task<(HttpStatusCode? StatusCode, string? Error, Guest? Guest)> ValidateUpdateGuestAsync(
        int guestId,
        UpdateGuestDto request)
    {
        var guest = await context.Guests.FindAsync(guestId);
        if (guest == null)
        {
            return (HttpStatusCode.NotFound, "Guest not found.", null);
        }

        var emailAlreadyExists = await context.Guests
            .AnyAsync(other => other.Id != guestId && other.Email.ToLower() == request.Email.ToLower());
        if (emailAlreadyExists)
        {
            return (HttpStatusCode.Conflict, "A guest with this email address already exists.", null);
        }

        return (null, null, guest);
    }

    public async Task<(HttpStatusCode? StatusCode, string? Error, Guest? Guest)> ValidateGuestDeletionAsync(int guestId)
    {
        var guest = await context.Guests.FindAsync(guestId);
        if (guest == null)
        {
            return (HttpStatusCode.NotFound, "Guest not found.", null);
        }

        var hasReview = await context.Reviews
            .AnyAsync(review => review.Booking.GuestId == guestId);
        if (hasReview)
        {
            return (HttpStatusCode.UnprocessableEntity, "A guest with reviews cannot be deleted.", null);
        }

        var hasBooking = await context.Bookings
            .AnyAsync(booking => booking.GuestId == guestId);
        if (hasBooking)
        {
            return (HttpStatusCode.UnprocessableEntity, "A guest with bookings cannot be deleted.", null);
        }

        return (null, null, guest);
    }
}
