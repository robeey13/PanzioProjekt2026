using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PanzioProjekt2026.DTOs.Booking;
using PanzioProjekt2026.Models;

namespace PanzioProjekt2026.Data
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookingController : ControllerBase
    {
        private readonly PanzioDbContext _context;

        public BookingController(PanzioDbContext context)
        {
            _context = context;
        }

        // GET: api/Booking
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Booking>>> GetBookings()
        {
            return await _context.Bookings.ToListAsync();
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

            if (request.CheckOut <= request.CheckIn)
            {
                return BadRequest("Check-out date must be after check-in date.");
            }

            if (request.NumberOfGuests > booking.Room.RoomType.Capacity)
            {
                return BadRequest("The number of guests exceeds the room capacity.");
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
            if (request.CheckOut <= request.CheckIn)
            {
                return BadRequest("Check-out date must be after check-in date.");
            }

            var guestExists = await _context.Guests.AnyAsync(g => g.Id == request.GuestId);
            if (!guestExists)
            {
                return BadRequest("Guest not found.");
            }

            var room = await _context.Rooms
                .Include(r => r.RoomType)
                .FirstOrDefaultAsync(r => r.Id == request.RoomId);

            if (room == null)
            {
                return BadRequest("Room not found.");
            }

            if (!room.IsActive)
            {
                return BadRequest("Room is not active.");
            }

            if (request.NumberOfGuests > room.RoomType.Capacity)
            {
                return BadRequest("The number of guests exceeds the room capacity.");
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

            if (!Enum.IsDefined(request.Status))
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
    }
}
