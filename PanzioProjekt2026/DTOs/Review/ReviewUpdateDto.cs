using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace PanzioProjekt2026.DTOs;

public class ReviewUpdateDto
{
    [Range(1, 5)]
    public int Rating { get; set; }

    public string? Comment { get; set; }
}