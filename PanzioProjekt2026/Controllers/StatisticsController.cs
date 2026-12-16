using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PanzioProjekt2026.Data;
using PanzioProjekt2026.DTOs;
using PanzioProjekt2026.DTOs.Statistics;
using PanzioProjekt2026.DTOs.Stats;
using PanzioProjekt2026.Models;
using PanzioProjekt2026.Services;

namespace PanzioProjekt2026.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StatisticsController : ControllerBase
{
    private readonly PanzioDbContext _context;
    private readonly IPaginationValidationService _paginationValidation;


    public StatisticsController(
        PanzioDbContext context,
        IPaginationValidationService paginationValidation)
    {
        _context = context;
        _paginationValidation = paginationValidation;
    }

    [HttpGet("room-types/occupancy")]
    public async Task<ActionResult<List<RoomTypeOccupancyDTO>>> GetRoomTypeOccupancy(
        DateOnly dateFrom,
        DateOnly dateTo)
    {
        if (dateFrom >= dateTo)
            return BadRequest("A kezdő dátumnak korábbinak kell lennie a záró dátumnál.");

        var periodNights = dateTo.DayNumber - dateFrom.DayNumber;

        var roomTypeData = _context.RoomTypes
            .Select(roomType => new
            {
                roomType.Id,
                roomType.Name,

                ActiveRoomCount = roomType.Rooms
                    .Count(room => room.IsActive),

                BookingCount = roomType.Rooms
                    .Where(room => room.IsActive)
                    .SelectMany(room => room.Bookings)
                    .Count(booking =>
                        booking.Status != BookingStatus.Cancelled &&
                        booking.CheckIn < dateTo &&
                        booking.CheckOut > dateFrom),

                BookedRoomNights = roomType.Rooms
                    .Where(room => room.IsActive)
                    .SelectMany(room => room.Bookings)
                    .Where(booking =>
                        booking.Status != BookingStatus.Cancelled &&
                        booking.CheckIn < dateTo &&
                        booking.CheckOut > dateFrom)
                    .Sum(booking =>
                        (booking.CheckOut > dateTo
                            ? dateTo.DayNumber
                            : booking.CheckOut.DayNumber)
                        -
                        (booking.CheckIn < dateFrom
                            ? dateFrom.DayNumber
                            : booking.CheckIn.DayNumber))
            });

        var result = await roomTypeData
            .Select(data => new RoomTypeOccupancyDTO
            {
                RoomTypeId = data.Id,
                RoomTypeName = data.Name,
                ActiveRoomCount = data.ActiveRoomCount,
                BookingCount = data.BookingCount,
                BookedRoomNights = data.BookedRoomNights,
                AvailableRoomNights = data.ActiveRoomCount * periodNights,
                OccupancyPercentage = data.ActiveRoomCount == 0
                    ? 0
                    : (double)data.BookedRoomNights * 100
                        / (data.ActiveRoomCount * periodNights)
            })
            .OrderBy(item => item.RoomTypeName)
            .ToListAsync();

            foreach (var item in result)
            {
                item.OccupancyPercentage = Math.Round(item.OccupancyPercentage, 1);
            }

        return Ok(result);
    }

    [HttpGet("revenue")]
    public async Task<ActionResult<RevenueStatsDTO>> GetRevenue(
    DateOnly dateFrom,
    DateOnly dateTo)
    {
        if (dateFrom >= dateTo)
            return BadRequest("A kezdő dátumnak korábbinak kell lennie a záró dátumnál.");

        var bookings = _context.Bookings
            .AsNoTracking()
            .Where(booking =>
                booking.CheckIn >= dateFrom &&
                booking.CheckIn < dateTo);

        var completedBookings = bookings
            .Where(booking => booking.Status == BookingStatus.CheckedOut);

        var pendingBookings = bookings
            .Where(booking => booking.Status == BookingStatus.Pending);

        var result = new RevenueStatsDTO
        {
            DateFrom = dateFrom,
            DateTo = dateTo,
            CompletedBookingCount = await completedBookings.CountAsync(),
            CompletedRevenue =
                await completedBookings.SumAsync(booking => (decimal?)booking.TotalPrice) ?? 0m,
            PendingBookingCount = await pendingBookings.CountAsync(),
            PendingTotal =
                await pendingBookings.SumAsync(booking => (decimal?)booking.TotalPrice) ?? 0m
        };

        return Ok(result);
    }

    [HttpGet("room-ratings")]
    public async Task<ActionResult<PagedResponse<RoomAverageRatingDTO>>> GetRoomRatings(
    int page = 1,
    int pageSize = 10,
    string sortBy = "roomNumber",
    bool descending = false)
    {
        var error = _paginationValidation.Validate(page, pageSize);

        if (error is not null)
            return BadRequest(error);

        sortBy = sortBy.ToLowerInvariant();

        if (sortBy != "roomnumber" && sortBy != "rating")
            return BadRequest("A sortBy értéke roomNumber vagy rating lehet.");

        var query = _context.Rooms
            .AsNoTracking()
            .Select(room => new RoomAverageRatingDTO
            {
                RoomId = room.Id,
                RoomNumber = room.Number,

                ReviewCount = _context.Reviews
                    .Count(review => review.Booking.RoomId == room.Id),

                AverageRating = _context.Reviews
                    .Where(review => review.Booking.RoomId == room.Id)
                    .Select(review => (double?)review.Rating)
                    .Average()
            });

        var totalCount = await query.CountAsync();

        IOrderedQueryable<RoomAverageRatingDTO> orderedQuery;

        if (sortBy == "rating")
        {
            orderedQuery = descending
                ? query.OrderByDescending(item => item.AverageRating).ThenBy(item => item.RoomId)
                : query.OrderBy(item => item.AverageRating).ThenBy(item => item.RoomId);
        }
        else
        {
            orderedQuery = descending
                ? query.OrderByDescending(item => item.RoomNumber).ThenBy(item => item.RoomId)
                : query.OrderBy(item => item.RoomNumber).ThenBy(item => item.RoomId);
        }

        var items = await orderedQuery
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var maxPage = (int)Math.Ceiling(totalCount / (double)pageSize);

        return Ok(new PagedResponse<RoomAverageRatingDTO>
        {
            CurrentPage = page,
            MaxPage = maxPage,
            PageSize = pageSize,
            TotalCount = totalCount,
            Items = items
        });
    }

    [HttpGet("top-guests")]
    public async Task<ActionResult<PagedResponse<TopGuestDTO>>> GetTopGuests(
    int page = 1,
    int pageSize = 10,
    bool descending = true)
    {
        var error = _paginationValidation.Validate(page, pageSize);

        if (error is not null)
            return BadRequest(error);

        var query = _context.Guests
            .AsNoTracking()
            .Where(guest => guest.Bookings.Any(
                booking => booking.Status != BookingStatus.Cancelled))
            .Select(guest => new TopGuestDTO
            {
                GuestId = guest.Id,
                GuestName = guest.Name,
                BookingCount = guest.Bookings.Count(
                    booking => booking.Status != BookingStatus.Cancelled)
            });

        var totalCount = await query.CountAsync();

        IOrderedQueryable<TopGuestDTO> orderedQuery;

        
        orderedQuery = descending ? query.OrderByDescending(item => item.BookingCount).ThenBy(item => item.GuestId)
                : query.OrderBy(item => item.BookingCount).ThenBy(item => item.GuestId);
       

        var items = await orderedQuery
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var maxPage = (int)Math.Ceiling(totalCount / (double)pageSize);

        return Ok(new PagedResponse<TopGuestDTO>
        {
            CurrentPage = page,
            MaxPage = maxPage,
            PageSize = pageSize,
            TotalCount = totalCount,
            Items = items
        });
    }
}