namespace PanzioProjekt2026.DTOs.Stats
{
    public class RoomAverageRatingDTO
    {
        public int RoomId { get; set; }
        public int RoomNumber { get; set; }
        public int ReviewCount { get; set; }
        public double? AverageRating { get; set; }
    }
}
