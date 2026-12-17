using System.ComponentModel.DataAnnotations;

namespace PanzioProjekt2026.DTOs.Guests;

public class UpdateGuestDto
{
    [Range(1, int.MaxValue)]
    public int Version { get; set; }

    [Required, MaxLength(100)] 
    public string Name { get; set; } = string.Empty;
    
    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;
    
    [MaxLength(30)]
    public string? Phone { get; set; }
}