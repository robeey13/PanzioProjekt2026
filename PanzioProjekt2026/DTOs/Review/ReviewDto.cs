using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace PanzioProjekt2026.DTOs;

public class ReviewDto
{
    public int Id { get; set; }
    public int Version { get; set; }

    public int BookingId { get; set; }
    
    [Range(1, 5)]
    public int Rating { get; set; }

    public string? Comment { get; set; }

    public DateTime CreatedAt { get; set; }
}