using System.Net;
using Microsoft.EntityFrameworkCore;
using PanzioProjekt2026.Data;
using PanzioProjekt2026.DTOs;
using PanzioProjekt2026.Models;

namespace PanzioProjekt2026.Services;

public interface IReviewValidationService
{
    string? ValidateFilters(int? guestId, int? rating, int? sortBy);
    Task<(HttpStatusCode? StatusCode, string? Error)> ValidateCreateReviewAsync(ReviewCreateDto request);
    Task<(HttpStatusCode? StatusCode, string? Error, Review? Review)> ValidateUpdateReviewAsync(
        int reviewId,
        ReviewUpdateDto request);
    Task<(HttpStatusCode? StatusCode, string? Error, Review? Review)> ValidateReviewDeletionAsync(int reviewId);
}

public class ReviewValidationService(PanzioDbContext context) : IReviewValidationService
{
    public string? ValidateFilters(int? guestId, int? rating, int? sortBy)
    {
        if (guestId.HasValue && guestId.Value <= 0)
        {
            return "guestId must be a positive integer.";
        }

        if (rating.HasValue && rating.Value is < 1 or > 5)
        {
            return "rating must be between 1 and 5.";
        }

        if (sortBy.HasValue && sortBy.Value is not (0 or 1))
        {
            return "Invalid sortBy value. Use Rating or CreatedAt.";
        }

        return null;
    }

    public async Task<(HttpStatusCode? StatusCode, string? Error)> ValidateCreateReviewAsync(ReviewCreateDto request)
    {
        if (request.BookingId <= 0)
        {
            return (HttpStatusCode.BadRequest, "BookingId must be a positive integer.");
        }

        if (request.Rating is < 1 or > 5)
        {
            return (HttpStatusCode.BadRequest, "Rating must be between 1 and 5.");
        }

        var booking = await context.Bookings
            .FirstOrDefaultAsync(booking => booking.Id == request.BookingId);
        if (booking == null)
        {
            return (HttpStatusCode.NotFound, "Booking not found.");
        }

        if (booking.Status != BookingStatus.CheckedOut)
        {
            return (HttpStatusCode.UnprocessableEntity, "A review can only be created for a checked-out booking.");
        }

        var reviewExists = await context.Reviews.AnyAsync(review => review.BookingId == request.BookingId);
        if (reviewExists)
        {
            return (HttpStatusCode.Conflict, "A review already exists for this booking.");
        }

        return (null, null);
    }

    public async Task<(HttpStatusCode? StatusCode, string? Error, Review? Review)> ValidateUpdateReviewAsync(
        int reviewId,
        ReviewUpdateDto request)
    {
        if (request.Rating is < 1 or > 5)
        {
            return (HttpStatusCode.BadRequest, "Rating must be between 1 and 5.", null);
        }

        var review = await context.Reviews.FindAsync(reviewId);
        if (review == null)
        {
            return (HttpStatusCode.NotFound, "Review not found.", null);
        }

        return (null, null, review);
    }

    public async Task<(HttpStatusCode? StatusCode, string? Error, Review? Review)> ValidateReviewDeletionAsync(int reviewId)
    {
        var review = await context.Reviews.FindAsync(reviewId);
        if (review == null)
        {
            return (HttpStatusCode.NotFound, "Review not found.", null);
        }

        return (null, null, review);
    }
}
