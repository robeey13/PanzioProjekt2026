using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PanzioProjekt2026.Data;
using PanzioProjekt2026.DTOs;
using PanzioProjekt2026.DTOs.Room;
using PanzioProjekt2026.Models;
using PanzioProjekt2026.Services;

namespace PanzioProjekt2026.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RoomController : ControllerBase
{
    private readonly PanzioDbContext _context;
    private readonly IPaginationValidationService _paginationValidation;

    public RoomController(
        PanzioDbContext context,
        IPaginationValidationService paginationValidation)
    {
        _context = context;
        _paginationValidation = paginationValidation;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResponse<RoomDTO>>> GetRooms(
    int page = 1,
    int pageSize = 10,
    string sortBy = "number",
    bool descending = false,
    int? floor = null,
    int? roomTypeId = null,
    bool? isActive = null)
    {
        var error = _paginationValidation.Validate(page, pageSize);

        if (error is not null)
            return BadRequest(error);

        var query = _context.Rooms.AsNoTracking();

        if (floor.HasValue)
            query = query.Where(room => room.Floor == floor.Value);

        if (roomTypeId.HasValue)
        {
            if (roomTypeId.Value < 1)
                return BadRequest("A szobatípus azonosítójának pozitív számnak kell lennie.");

            query = query.Where(room => room.RoomTypeId == roomTypeId.Value);
        }

        if (isActive.HasValue)
            query = query.Where(room => room.IsActive == isActive.Value);

        var totalCount = await query.CountAsync();

        sortBy = sortBy.ToLowerInvariant();

        if (sortBy != "number" && sortBy != "floor" && sortBy != "capacity" && sortBy != "price")
            return BadRequest("A sortBy értéke number, floor, capacity vagy price lehet.");

        var orderedQuery = query.OrderBy(room => room.Number);

        if (sortBy == "floor")
        {
            orderedQuery = descending
                ? query.OrderByDescending(room => room.Floor).ThenBy(room => room.Id)
                : query.OrderBy(room => room.Floor).ThenBy(room => room.Id);
        }
        else if (sortBy == "capacity")
        {
            orderedQuery = descending
                ? query.OrderByDescending(room => room.RoomType.Capacity).ThenBy(room => room.Id)
                : query.OrderBy(room => room.RoomType.Capacity).ThenBy(room => room.Id);
        }
        else if (sortBy == "price")
        {
            orderedQuery = descending
                ? query.OrderByDescending(room => room.RoomType.PricePerNight).ThenBy(room => room.Id)
                : query.OrderBy(room => room.RoomType.PricePerNight).ThenBy(room => room.Id);
        }
        else
        {
            orderedQuery = descending
                ? query.OrderByDescending(room => room.Number).ThenBy(room => room.Id)
                : query.OrderBy(room => room.Number).ThenBy(room => room.Id);
        }

        var rooms = await orderedQuery
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(room => new RoomDTO
            {
                Id = room.Id,
                Number = room.Number,
                Floor = room.Floor,
                RoomTypeId = room.RoomTypeId,
                RoomTypeName = room.RoomType.Name,
                Capacity = room.RoomType.Capacity,
                PricePerNight = room.RoomType.PricePerNight,
                IsActive = room.IsActive
            })
            .ToListAsync();

        var maxPage = (int)Math.Ceiling(totalCount / (double)pageSize);

        if (totalCount == 0)
            return Ok("Nem található megfelelő szoba / szobák.");

        return Ok(new PagedResponse<RoomDTO>
        {
            CurrentPage = page,
            MaxPage = maxPage,
            PageSize = pageSize,
            TotalCount = totalCount,
            Items = rooms
        });
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<RoomDTO>> GetRoomById(int id)
    {
        var room = await _context.Rooms
            .AsNoTracking()
            .Where(room => room.Id == id)
            .Select(room => new RoomDTO
            {
                Id = room.Id,
                Number = room.Number,
                Floor = room.Floor,
                RoomTypeId = room.RoomTypeId,
                RoomTypeName = room.RoomType.Name,
                Capacity = room.RoomType.Capacity,
                PricePerNight = room.RoomType.PricePerNight,
                IsActive = room.IsActive
            })
            .FirstOrDefaultAsync();

        if (room is null)
            return NotFound("Nem létezik ilyen ID-vel rendelkező szoba.");
        

        return Ok(room);
    }

    [HttpGet("available")]
    public async Task<ActionResult<PagedResponse<RoomDTO>>> GetAvailableRooms(
    DateOnly checkIn,
    DateOnly checkOut,
    int guests,
    int page = 1,
    int pageSize = 10,
    string sortBy = "number",
    bool descending = false)
    {
        var pageError = _paginationValidation.Validate(page, pageSize);

        if (pageError is not null)
            return BadRequest(pageError);

        if (checkIn >= checkOut)
            return BadRequest("A távozás dátumának az érkezés után kell lennie.");

        if (guests < 1 || guests > 10)
            return BadRequest("A vendégek száma 1 és 10 között legyen.");

        var query = _context.Rooms
            .AsNoTracking()
            .Where(room =>
                room.IsActive &&
                room.RoomType.Capacity >= guests &&
                !_context.Bookings.Any(booking =>
                    booking.RoomId == room.Id &&
                    booking.Status != BookingStatus.Cancelled &&
                    booking.CheckIn < checkOut &&
                    booking.CheckOut > checkIn));

        var totalCount = await query.CountAsync();

        sortBy = sortBy.ToLowerInvariant();

        if (sortBy != "number" && sortBy != "floor" && sortBy != "capacity")
            return BadRequest("A sortBy értéke number, floor vagy capacity lehet.");

        IOrderedQueryable<Room> orderedRooms;

        if (sortBy == "floor")
        {
            orderedRooms = descending
                ? query.OrderByDescending(room => room.Floor).ThenBy(room => room.Id)
                : query.OrderBy(room => room.Floor).ThenBy(room => room.Id);
        }
        else if (sortBy == "capacity")
        {
            orderedRooms = descending
                ? query.OrderByDescending(room => room.RoomType.Capacity).ThenBy(room => room.Id)
                : query.OrderBy(room => room.RoomType.Capacity).ThenBy(room => room.Id);
        }
        else
        {
            orderedRooms = descending
                ? query.OrderByDescending(room => room.Number).ThenBy(room => room.Id)
                : query.OrderBy(room => room.Number).ThenBy(room => room.Id);
        }

        var rooms = await orderedRooms
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(room => new RoomDTO
            {
                Id = room.Id,
                Number = room.Number,
                Floor = room.Floor,
                RoomTypeId = room.RoomTypeId,
                RoomTypeName = room.RoomType.Name,
                Capacity = room.RoomType.Capacity,
                PricePerNight = room.RoomType.PricePerNight,
                IsActive = room.IsActive
            })
            .ToListAsync();

        var maxPage = (int)Math.Ceiling(totalCount / (double)pageSize);

        return Ok(new PagedResponse<RoomDTO>
        {
            CurrentPage = page,
            MaxPage = maxPage,
            PageSize = pageSize,
            TotalCount = totalCount,
            Items = rooms
        });
    }

    [HttpPost]
    public async Task<ActionResult<RoomDTO>> CreateRoom(RoomCreateDTO dto)
    {
        var numberExists = await _context.Rooms
            .AnyAsync(room => room.Number == dto.Number);

        if (numberExists)
            return Conflict("Ez a szobaszám már foglalt.");

        var roomType = await _context.RoomTypes
            .FindAsync(dto.RoomTypeId);

        if (roomType is null)
            return NotFound("A megadott szobatípus nem található.");

        var room = new Room
        {
            Number = dto.Number,
            Floor = dto.Floor,
            RoomTypeId = dto.RoomTypeId,
            IsActive = dto.IsActive
        };

        _context.Rooms.Add(room);
        await _context.SaveChangesAsync();

        var result = new RoomDTO
        {
            Id = room.Id,
            Number = room.Number,
            Floor = room.Floor,
            RoomTypeId = room.RoomTypeId,
            RoomTypeName = roomType.Name,
            Capacity = roomType.Capacity,
            PricePerNight = roomType.PricePerNight,
            IsActive = room.IsActive
        };

        return CreatedAtAction(
            nameof(GetRoomById),
            new { id = room.Id },
            result);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateRoom(int id, RoomCreateDTO dto)
    {
        var room = await _context.Rooms.FindAsync(id);

        if (room is null)
            return NotFound("A szoba nem található.");

        var numberExists = await _context.Rooms
            .AnyAsync(item => item.Id != id && item.Number == dto.Number);

        if (numberExists)
            return Conflict("Ezt a szobaszámot már egy másik szoba használja.");

        var roomTypeExists = await _context.RoomTypes
            .AnyAsync(item => item.Id == dto.RoomTypeId);

        if (!roomTypeExists)
            return NotFound("A megadott szobatípus nem található.");

        room.Number = dto.Number;
        room.Floor = dto.Floor;
        room.RoomTypeId = dto.RoomTypeId;
        room.IsActive = dto.IsActive;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteRoom(int id)
    {
        var room = await _context.Rooms.FindAsync(id);

        if (room is null)
            return NotFound("A szoba nem található.");

        var hasBookings = await _context.Bookings
            .AnyAsync(booking => booking.RoomId == id);

        if (hasBookings)
            return Conflict("A szoba nem törölhető, mert foglalások tartoznak hozzá.");

        _context.Rooms.Remove(room);
       
        await _context.SaveChangesAsync();

        return Ok("A szoba sikeresen törölve lett.");
    }


}