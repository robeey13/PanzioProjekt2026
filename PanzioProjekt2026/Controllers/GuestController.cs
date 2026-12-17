using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.Sqlite;
using PanzioProjekt2026.Data;
using PanzioProjekt2026.DTOs;
using PanzioProjekt2026.DTOs.Guests;
using PanzioProjekt2026.Models;
using PanzioProjekt2026.Services;

namespace PanzioProjekt2026.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GuestController : ControllerBase
    {
        private readonly PanzioDbContext _context;
        private readonly IPaginationValidationService _paginationValidationService;
        private readonly IGuestValidationService _guestValidationService;

        public GuestController(
            PanzioDbContext context,
            IPaginationValidationService paginationValidationService,
            IGuestValidationService guestValidationService)
        {
            _context = context;
            _paginationValidationService = paginationValidationService;
            _guestValidationService = guestValidationService;
        }

        // GET: api/Guest
        [HttpGet]
        public async Task<ActionResult<PagedResponse<GuestDto>>> GetGuests(
                [FromQuery] GuestSortBy? sortBy,
                [FromQuery] bool descending = false,
                [FromQuery] int page = 1,
                [FromQuery] int pageSize = 10)
        {
            var paginationerror = _paginationValidationService.Validate(page, pageSize);
            if (paginationerror != null)
            {
                return BadRequest(paginationerror);
            }
            if (sortBy.HasValue && !Enum.IsDefined(sortBy.Value))
            {
                return BadRequest("Invalid sortBy value.");
            }
            var offset = ((long)page - 1) * pageSize;
            var guests = _context.Guests.AsQueryable();

            if (sortBy != null)
            {
                guests = sortBy switch
                {
                    GuestSortBy.Name => descending
                        ? guests.OrderByDescending(g => g.Name).ThenBy(g => g.Id)
                        : guests.OrderBy(g => g.Name).ThenBy(g => g.Id),
                    GuestSortBy.RegisteredAt => descending
                        ? guests.OrderByDescending(g => g.RegisteredAt).ThenBy(g => g.Id)
                        : guests.OrderBy(g => g.RegisteredAt).ThenBy(g => g.Id),
                    _ => guests.OrderBy(g => g.Id)
                };
            }
            else
            {
                guests = guests.OrderBy(g => g.Name).ThenBy(g => g.Id);
            }
            var totalCount = await guests.CountAsync();
            var items = await guests
                .Skip((int)offset)
                .Take(pageSize)
                .Select(g => new GuestDto
                {
                    Id = g.Id,
                    Version = g.Version,
                    Name = g.Name,
                    Email = g.Email,
                    Phone = g.Phone,
                    RegisteredAt = g.RegisteredAt
                })
                .ToListAsync();
            var maxPage = totalCount == 0
                ? 0
                : (int)((totalCount + (long)pageSize - 1) / pageSize);
            return new PagedResponse<GuestDto>
            {
                CurrentPage = page,
                MaxPage = maxPage,
                PageSize = pageSize,
                TotalCount = totalCount,
                Items = items
                
            };
        }

        // GET: api/Guest/5
        [HttpGet("{id}")]
        public async Task<ActionResult<GuestDto>> GetGuest(int id)
        {
            var guest = await _context.Guests.FindAsync(id);

            if (guest == null)
            {
                return NotFound();
            }

            return new GuestDto
            {
                Id = guest.Id,
                Version = guest.Version,
                Name = guest.Name,
                Email = guest.Email,
                Phone = guest.Phone,
                RegisteredAt = guest.RegisteredAt
            };
        }

        // PUT: api/Guest/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutGuest(int id, UpdateGuestDto request)
        {
            var (statusCode, validationError, guest) =
                await _guestValidationService.ValidateUpdateGuestAsync(id, request);
            if (validationError != null)
            {
                return StatusCode((int)statusCode!.Value, validationError);
            }

            if (guest == null)
            {
                throw new InvalidOperationException("Guest validation succeeded without returning a guest.");
            }

            guest.Name = request.Name;
            guest.Email = request.Email;
            guest.Phone = request.Phone;
            _context.Entry(guest).Property(g => g.Version).OriginalValue = request.Version;
            guest.Version = request.Version + 1;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!GuestExists(id))
                {
                    return NotFound();
                }

                return Conflict("This guest was changed by another request. Reload it and retry.");
            }
            catch (DbUpdateException exception) when (IsGuestEmailUniqueViolation(exception))
            {
                return Conflict("A guest with this email address already exists.");
            }

            return NoContent();
        }

        // POST: api/Guest
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<GuestDto>> PostGuest(CreateGuestDto request)
        {
            var (statusCode, validationError) = await _guestValidationService.ValidateCreateGuestAsync(request);
            if (validationError != null)
            {
                return StatusCode((int)statusCode!.Value, validationError);
            }

            var guest = new Guest
            {
                Name = request.Name,
                Email = request.Email,
                Phone = request.Phone,
                RegisteredAt = DateTime.UtcNow
            };

            _context.Guests.Add(guest);
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException exception) when (IsGuestEmailUniqueViolation(exception))
            {
                return Conflict("A guest with this email address already exists.");
            }

            var guestDto = new GuestDto
            {
                Id = guest.Id,
                Version = guest.Version,
                Name = guest.Name,
                Email = guest.Email,
                Phone = guest.Phone,
                RegisteredAt = guest.RegisteredAt
            };

            return CreatedAtAction("GetGuest", new { id = guest.Id }, guestDto);
        }

        // DELETE: api/Guest/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteGuest(int id)
        {
            var (statusCode, validationError, guest) =
                await _guestValidationService.ValidateGuestDeletionAsync(id);
            if (validationError != null)
            {
                return StatusCode((int)statusCode!.Value, validationError);
            }

            if (guest == null)
            {
                throw new InvalidOperationException("Guest validation succeeded without returning a guest.");
            }

            _context.Guests.Remove(guest);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool GuestExists(int id)
        {
            return _context.Guests.Any(e => e.Id == id);
        }

        private static bool IsGuestEmailUniqueViolation(DbUpdateException exception)
        {
            return exception.InnerException is SqliteException sqliteException
                && sqliteException.SqliteExtendedErrorCode == 2067
                && sqliteException.Message.Contains("Guests.Email", StringComparison.OrdinalIgnoreCase);
        }

        public enum GuestSortBy
        {
            Name,
            RegisteredAt
        }
    }
}