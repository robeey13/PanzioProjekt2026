namespace PanzioProjekt2026.DTOs.Stats
{
    public class RoomTypeOccupancyDTO
    {
        public int RoomTypeId { get; set; }

        public string RoomTypeName { get; set; } = string.Empty;
        
        public int ActiveRoomCount { get; set; }
        
        public int BookingCount { get; set; }
        
        public int BookedRoomNights { get; set; }
        
        public int AvailableRoomNights { get; set; }
        
        public double OccupancyPercentage { get; set; }
    }
}
