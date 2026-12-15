using System.ComponentModel.DataAnnotations;

namespace PanzioProjekt2026.DTOs.Room;

public class RoomCreateDTO
{
    [Range(1, int.MaxValue)]
    public int Number { get; set; } = 1;

    public int Floor { get; set; }

    [Range(1, int.MaxValue)]
    public int RoomTypeId { get; set; } = 1;

    public bool IsActive { get; set; }
}