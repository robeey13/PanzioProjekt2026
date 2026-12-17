using System.ComponentModel.DataAnnotations;

namespace PanzioProjekt2026.DTOs.Guests;

public class GuestDto
{
    public int Id { get; set; }
    public int Version { get; set; }

    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    public string? Phone { get; set; }

    public DateTime RegisteredAt { get; set; }
}