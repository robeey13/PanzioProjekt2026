using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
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
        public async Task<ActionResult<PagedResponse>> GetBookings(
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

            var offset = ((long)page - 1) * pageSize;
            var bookings = _context.Bookings.AsQueryable();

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

            return new PagedResponse
            {
                CurrentPage = page,
                MaxPage = maxPage,
                PageSize = pageSize,
                TotalCount = totalCount,
                Items = items
            };
        }

        // GET: api/Booking/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Booking>> GetBooking(int id)
        {
            var booking = await _context.Bookings.FindAsync(id);

            if (booking == null)
            {
                return NotFound();
            }

            return booking;
        }

        // PUT: api/Booking/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutBooking(int id, UpdateBooking request)
        {
            var booking = await _context.Bookings
                .Include(b => b.Room)
                .ThenInclude(r => r.RoomType)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (booking == null)
            {
                return NotFound();
            }

            var dateError = _validationService.ValidateStayDates(request.CheckIn, request.CheckOut);
            if (dateError != null)
            {
                return BadRequest(dateError);
            }

            var guestCountError = _validationService.ValidateGuestCount(
                request.NumberOfGuests,
                booking.Room.RoomType.Capacity);
            if (guestCountError != null)
            {
                return BadRequest(guestCountError);
            }

            booking.CheckIn = request.CheckIn;
            booking.CheckOut = request.CheckOut;
            booking.NumberOfGuests = request.NumberOfGuests;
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
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/Booking
        [HttpPost]
        public async Task<ActionResult<Booking>> PostBooking([FromBody] CreateBooking request)
        {
            var (validationError, room) = await _validationService.ValidateCreateBookingAsync(request);
            if (validationError != null)
            {
                return BadRequest(validationError);
            }

            if (room == null)
            {
                throw new InvalidOperationException("Booking validation succeeded without returning a room.");
            }

            var booking = new Booking
            {
                GuestId = request.GuestId,
                RoomId = request.RoomId,
                CheckIn = request.CheckIn,
                CheckOut = request.CheckOut,
                NumberOfGuests = request.NumberOfGuests,
                Status = BookingStatus.Pending,
                TotalPrice = (request.CheckOut.DayNumber - request.CheckIn.DayNumber)
                    * room.RoomType.PricePerNight,
                CreatedAt = DateTime.UtcNow
            };

            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetBooking", new { id = booking.Id }, booking);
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

            if (!_validationService.IsValidStatus(request.Status))
            {
                return BadRequest("Invalid booking status.");
            }

            booking.Status = request.Status;
            await _context.SaveChangesAsync();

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

            _context.Bookings.Remove(booking);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool BookingExists(int id)
        {
            return _context.Bookings.Any(e => e.Id == id);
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
