using System.Text.Json.Serialization;

namespace PanzioProjekt2026.Models
{
    public class Room
    {
        public int Id { get; set; }


        public int Number { get; set; }


        public int Floor { get; set; }


        public int RoomTypeId { get; set; }


        public RoomType RoomType { get; set; } = null!;


        public bool IsActive { get; set; }


        [JsonIgnore]
        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }
}
