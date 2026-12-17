using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace PanzioProjekt2026.DTOs;

public class ReviewUpdateDto
{
    [Range(1, int.MaxValue)]
    public int Version { get; set; }

    [Range(1, 5)]
    public int Rating { get; set; }

    [MaxLength(1000)]
    public string? Comment { get; set; }
}