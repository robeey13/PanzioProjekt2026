using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PanzioProjekt2026.Data;
using PanzioProjekt2026.DTOs;
using PanzioProjekt2026.Models;
using PanzioProjekt2026.Services;

namespace PanzioProjekt2026.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RoomTypesController : ControllerBase
{
    private readonly PanzioDbContext _context;
    private readonly IPaginationValidationService _paginationValidation;

    public RoomTypesController(
        PanzioDbContext context,
        IPaginationValidationService paginationValidation)
    {
        _context = context;
        _paginationValidation = paginationValidation;
    }

    [HttpGet]
    public async Task<ActionResult<List<RoomTypeDTO>>> GetRoomTypes(int page = 1, int pageSize = 10)
    {
        var error = _paginationValidation.Validate(page, pageSize);

        if (error is not null)
            return BadRequest(error);

        var roomTypes = await _context.RoomTypes
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .AsNoTracking()
            .Select(roomType => new RoomTypeDTO
            {
                Id = roomType.Id,
                Name = roomType.Name,
                Capacity = roomType.Capacity,
                PricePerNight = roomType.PricePerNight,
                Description = roomType.Description
            })
            .ToListAsync();

        return Ok(roomTypes);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<RoomTypeDTO>> GetById(int id)
    {
        var roomType = await _context.RoomTypes
            .AsNoTracking()
            .Where(item => item.Id == id)
            .Select(item => new RoomTypeDTO
            {
                Id = item.Id,
                Name = item.Name,
                Capacity = item.Capacity,
                PricePerNight = item.PricePerNight,
                Description = item.Description
            })
            .FirstOrDefaultAsync();

        if (roomType is null)
            return NotFound();

        return Ok(roomType);
    }

    [HttpPost]
    public async Task<ActionResult<RoomTypeDTO>> Create(RoomTypeCreateDTO dto)
    {
        var nameExists = await _context.RoomTypes
            .AnyAsync(roomType => roomType.Name == dto.Name);

        if (nameExists)
            return Conflict("Már létezik ilyen nevű szobatípus.");

        var roomType = new RoomType
        {
            Name = dto.Name,
            Capacity = dto.Capacity,
            PricePerNight = dto.PricePerNight,
            Description = dto.Description
        };

        _context.RoomTypes.Add(roomType);
        await _context.SaveChangesAsync();

        var result = new RoomTypeDTO
        {
            Id = roomType.Id,
            Name = roomType.Name,
            Capacity = roomType.Capacity,
            PricePerNight = roomType.PricePerNight,
            Description = roomType.Description
        };

        return CreatedAtAction(nameof(GetById), new { id = roomType.Id }, result);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, RoomTypeCreateDTO dto)
    {
        var roomType = await _context.RoomTypes.FindAsync(id);

        if (roomType is null)
            return NotFound();

        var nameExists = await _context.RoomTypes
            .AnyAsync(item => item.Id != id && item.Name == dto.Name);

        if (nameExists)
            return Conflict("Már létezik ilyen nevű szobatípus.");

        roomType.Name = dto.Name;
        roomType.Capacity = dto.Capacity;
        roomType.PricePerNight = dto.PricePerNight;
        roomType.Description = dto.Description;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var roomType = await _context.RoomTypes.FindAsync(id);

        if (roomType is null)
            return NotFound();

        var hasRooms = await _context.Rooms
            .AnyAsync(room => room.RoomTypeId == id);

        if (hasRooms)
            return Conflict("Nem törölhető, mert szobák tartoznak ehhez a típushoz.");

        _context.RoomTypes.Remove(roomType);
        await _context.SaveChangesAsync();

        return NoContent();
    }

}