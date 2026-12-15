using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PanzioProjekt2026.Data;
using PanzioProjekt2026.DTOs;
using PanzioProjekt2026.DTOs.Room;
using PanzioProjekt2026.Models;

namespace PanzioProjekt2026.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RoomController : ControllerBase
{
    private readonly PanzioDbContext _context;

    public RoomController(PanzioDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<List<RoomDTO>>> GetRooms()
    {
        var rooms = await _context.Rooms
            .AsNoTracking()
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

        return Ok(rooms);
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