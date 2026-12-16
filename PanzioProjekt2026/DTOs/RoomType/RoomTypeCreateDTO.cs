using System.ComponentModel.DataAnnotations;

namespace PanzioProjekt2026.DTOs;

public class RoomTypeCreateDTO
{
    [Required]
    [StringLength(50)]
    
    public string Name { get; set; } = string.Empty;

    [Range(1, 10)]
    public int Capacity { get; set; }

    [Range(typeof(decimal), "0.01", "999999999", ParseLimitsInInvariantCulture = true)]
    public decimal PricePerNight { get; set; }

    public string? Description { get; set; }
}
