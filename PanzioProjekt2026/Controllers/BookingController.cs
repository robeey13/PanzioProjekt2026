using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.Sqlite;
using PanzioProjekt2026.DTOs;
using PanzioProjekt2026.DTOs.Booking;
using PanzioProjekt2026.Models;
using PanzioProjekt2026.Services;

namespace PanzioProjekt2026.Data
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookingController : ControllerBase
    {
        private readonly PanzioDbContext _context;
        private readonly IBookingValidationService _validationService;
        private readonly IPaginationValidationService _paginationValidationService;

        public BookingController(
            PanzioDbContext context,
            IBookingValidationService validationService,
            IPaginationValidationService paginationValidationService)
        {
            _context = context;
            _validationService = validationService;
            _paginationValidationService = paginationValidationService;
        }

        // GET: api/Booking
        [HttpGet]
        public async Task<ActionResult<PagedResponse<BookingDto>>> GetBookings(
            [FromQuery] BookingStatus? bookingStatus,
            [FromQuery] int? guestId,
            [FromQuery] DateOnly? dateFrom,
            [FromQuery] DateOnly? dateTo,
            [FromQuery] BookingSortBy? sortBy,
            [FromQuery] bool descending = false,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
        {
            var dateRangeError = _validationService.ValidateDateRange(dateFrom, dateTo);
            if (dateRangeError != null)
            {
                return BadRequest(dateRangeError);
            }

            var paginationError = _paginationValidationService.Validate(page, pageSize);
            if (paginationError != null)
            {
                return BadRequest(paginationError);
            }

            if (sortBy.HasValue && !Enum.IsDefined(sortBy.Value))
            {
                return BadRequest("Invalid sortBy value.");
            }

            var offset = ((long)page - 1) * pageSize;
            var bookings = _context.Bookings
                .Include(b => b.Guest)
                .Include(b => b.Room)
                .ThenInclude(r => r.RoomType)
                .AsQueryable();

            if (bookingStatus.HasValue)
            {
                bookings = bookings.Where(b => b.Status == bookingStatus.Value);
            }

            if (guestId.HasValue)
            {
                bookings = bookings.Where(b => b.GuestId == guestId.Value);
            }

            if (dateFrom.HasValue)
            {
                bookings = bookings.Where(b => b.CheckOut >= dateFrom.Value);
            }

            if (dateTo.HasValue)
            {
                bookings = bookings.Where(b => b.CheckIn <= dateTo.Value);
            }

            if (sortBy != null)
            {
                bookings = sortBy.Value switch
                {
                    BookingSortBy.Price => descending
                        ? bookings.OrderByDescending(b => (double)b.TotalPrice).ThenBy(b => b.Id)
                        : bookings.OrderBy(b => (double)b.TotalPrice).ThenBy(b => b.Id),
                    BookingSortBy.CheckIn => descending
                        ? bookings.OrderByDescending(b => b.CheckIn).ThenBy(b => b.Id)
                        : bookings.OrderBy(b => b.CheckIn).ThenBy(b => b.Id),
                    BookingSortBy.CheckOut => descending
                        ? bookings.OrderByDescending(b => b.CheckOut).ThenBy(b => b.Id)
                        : bookings.OrderBy(b => b.CheckOut).ThenBy(b => b.Id),
                    BookingSortBy.CreatedAt => descending
                        ? bookings.OrderByDescending(b => b.CreatedAt).ThenBy(b => b.Id)
                        : bookings.OrderBy(b => b.CreatedAt).ThenBy(b => b.Id),
                    _ => bookings.OrderBy(b => b.Id)
                };
            }
            else
            {
                bookings = bookings.OrderBy(b => b.Id);
            }

            var totalCount = await bookings.CountAsync();
            var items = await bookings
                .Skip((int)offset)
                .Take(pageSize)
                .ToListAsync();
            var maxPage = totalCount == 0
                ? 0
                : (int)((totalCount + (long)pageSize - 1) / pageSize);

            return new PagedResponse<BookingDto>
            {
                CurrentPage = page,
                MaxPage = maxPage,
                PageSize = pageSize,
                TotalCount = totalCount,
                Items = items.Select(ToBookingDto).ToList()
            };
        }

        // GET: api/Booking/5
        [HttpGet("{id}")]
        public async Task<ActionResult<BookingDto>> GetBooking(int id)
        {
            var booking = await _context.Bookings
                .Include(b => b.Guest)
                .Include(b => b.Room)
                .ThenInclude(r => r.RoomType)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (booking == null)
            {
                return NotFound();
            }

            return ToBookingDto(booking);
        }

        // PUT: api/Booking/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutBooking(int id, UpdateBooking request)
        {
            await _context.Database.OpenConnectionAsync();
            try
            {
                var connection = (SqliteConnection)_context.Database.GetDbConnection();
                await using var sqliteTransaction = connection.BeginTransaction(deferred: false);
                await using var efTransaction = await _context.Database.UseTransactionAsync(sqliteTransaction);

                var (statusCode, validationError, booking) =
                    await _validationService.ValidateUpdateBookingAsync(id, request);
                if (validationError != null)
                {
                    return StatusCode((int)statusCode!.Value, validationError);
                }

                if (booking == null)
                {
                    throw new InvalidOperationException("Booking validation succeeded without returning a booking.");
                }

                booking.CheckIn = request.CheckIn;
                booking.CheckOut = request.CheckOut;
                booking.NumberOfGuests = request.NumberOfGuests;
                _context.Entry(booking).Property(b => b.Version).OriginalValue = request.Version;
                booking.Version = request.Version + 1;
                booking.TotalPrice = (request.CheckOut.DayNumber - request.CheckIn.DayNumber)
                    * booking.Room.RoomType.PricePerNight;

                try
                {
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BookingExists(id))
                    {
                        return NotFound();
                    }

                    return Conflict("This booking was changed by another request. Reload it and retry.");
                }

                await sqliteTransaction.CommitAsync();
                return NoContent();
            }
            finally
            {
                await _context.Database.CloseConnectionAsync();
            }
        }

        // POST: api/Booking
        [HttpPost]
        public async Task<ActionResult<BookingDto>> PostBooking([FromBody] CreateBooking request)
        {
            await _context.Database.OpenConnectionAsync();
            try
            {
                var connection = (SqliteConnection)_context.Database.GetDbConnection();
                await using var sqliteTransaction = connection.BeginTransaction(deferred: false);
                await using var efTransaction = await _context.Database.UseTransactionAsync(sqliteTransaction);

                var (statusCode, validationError, room) =
                    await _validationService.ValidateCreateBookingAsync(request);
                if (validationError != null)
                {
                    return StatusCode((int)statusCode!.Value, validationError);
                }

                if (room == null)
                {
                    throw new InvalidOperationException("Booking validation succeeded without returning a room.");
                }

                var booking = new Booking
                {
                    GuestId = request.GuestId,
                    RoomId = room.Id,
                    CheckIn = request.CheckIn,
                    CheckOut = request.CheckOut,
                    NumberOfGuests = request.NumberOfGuests,
                    Status = BookingStatus.Pending,
                    TotalPrice = (request.CheckOut.DayNumber - request.CheckIn.DayNumber)
                        * room.RoomType.PricePerNight,
                    CreatedAt = DateTime.UtcNow
                };
                booking.Guest = await _context.Guests.SingleAsync(g => g.Id == request.GuestId);
                booking.Room = room;

                _context.Bookings.Add(booking);
                await _context.SaveChangesAsync();
                await sqliteTransaction.CommitAsync();

                return CreatedAtAction("GetBooking", new { id = booking.Id }, ToBookingDto(booking));
            }
            finally
            {
                await _context.Database.CloseConnectionAsync();
            }
        }

        // PATCH: api/Booking/5/status
        [HttpPatch("{id}/status")]
        public async Task<IActionResult> UpdateBookingStatus(
            int id,
            UpdateBookingStatusRequest request)
        {
            var booking = await _context.Bookings.FindAsync(id);
            if (booking == null)
            {
                return NotFound();
            }

            if (!request.Status.HasValue)
            {
                return BadRequest("Status is required.");
            }

            _context.Entry(booking).Property(b => b.Version).OriginalValue = request.Version;

            var (statusCode, validationError) =
                _validationService.ValidateStatusTransition(booking, request.Status);
            if (validationError != null)
            {
                return StatusCode((int)statusCode!.Value, validationError);
            }

            booking.Status = request.Status.Value;
            booking.Version = request.Version + 1;
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!BookingExists(id))
                {
                    return NotFound();
                }

                return Conflict("This booking was changed by another request. Reload it and retry.");
            }

            return NoContent();
        }

        // DELETE: api/Booking/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBooking(int id)
        {
            var booking = await _context.Bookings.FindAsync(id);
            if (booking == null)
            {
                return NotFound();
            }

            var validationError = _validationService.ValidateBookingDeletion(booking.Status);
            if (validationError != null)
            {
                return UnprocessableEntity(validationError);
            }

            _context.Bookings.Remove(booking);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool BookingExists(int id)
        {
            return _context.Bookings.Any(e => e.Id == id);
        }

        private static BookingDto ToBookingDto(Booking booking)
        {
            return new BookingDto
            {
                Id = booking.Id,
                Version = booking.Version,
                GuestId = booking.GuestId,
                GuestName = booking.Guest.Name,
                RoomId = booking.RoomId,
                RoomNumber = booking.Room.Number,
                RoomTypeId = booking.Room.RoomTypeId,
                RoomTypeName = booking.Room.RoomType.Name,
                CheckIn = booking.CheckIn,
                CheckOut = booking.CheckOut,
                NumberOfGuests = booking.NumberOfGuests,
                Status = booking.Status,
                TotalPrice = booking.TotalPrice,
                CreatedAt = booking.CreatedAt
            };
        }

        public enum BookingSortBy
        {
            Price,
            CheckIn,
            CheckOut,
            CreatedAt
        }
    }

}