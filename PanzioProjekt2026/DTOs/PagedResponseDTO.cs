namespace PanzioProjekt2026.DTOs;

public class PagedResponse<T>
{
    public int CurrentPage { get; set; }
    public int MaxPage { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public IEnumerable<T> Items { get; set; } = [];
}