using System.ComponentModel.DataAnnotations;

namespace PanzioProjekt2026.Models
{
    public class RoomType
    {
        public int Id { get; set; }

        [Required, MaxLength(50)]
        public string Name { get; set; } = string.Empty;

        [Range(1, 10)]
        public int Capacity { get; set; }

        public decimal PricePerNight { get; set; }

        public string? Description { get; set; }

        public ICollection<Room> Rooms { get; set; } = new List<Room>();
    }
}
