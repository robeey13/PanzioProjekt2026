namespace PanzioProjekt2026.DTOs.Booking;

public class PagedResponse
{
    public int CurrentPage { get; set; }
    public int MaxPage { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public IEnumerable<PanzioProjekt2026.Models.Booking> Items { get; set; } = [];
}
