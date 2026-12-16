namespace PanzioProjekt2026.DTOs.Stats;

    public class RevenueStatsDTO
    {
        public DateOnly DateFrom { get; set; }
        public DateOnly DateTo { get; set; }
        public int CompletedBookingCount { get; set; }
        public decimal CompletedRevenue { get; set; }
        public int PendingBookingCount { get; set; }
        public decimal PendingTotal { get; set; }
    }