using System.ComponentModel.DataAnnotations;

namespace PanzioProjekt2026.DTOs.Guests;

public class UpdateGuestDto
{
    [Required, MaxLength(100)] 
    public string Name { get; set; } = string.Empty;
    
    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;
    
    public string? Phone { get; set; }
}