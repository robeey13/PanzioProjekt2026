namespace PanzioProjekt2026.DTOs.Statistics;

    public class TopGuestDTO
    {
        public int GuestId { get; set; }
        public string GuestName { get; set; } = string.Empty;
        public int BookingCount { get; set; }
    }