namespace PanzioProjekt2026.Services;

public interface IPaginationValidationService
{
    string? Validate(int page, int pageSize);
}

public class PaginationValidationService : IPaginationValidationService
{
    public string? Validate(int page, int pageSize)
    {
        if (page < 1 || pageSize < 1)
        {
            return "page and pageSize must be greater than zero.";
        }

        var offset = ((long)page - 1) * pageSize;
        if (offset > int.MaxValue)
        {
            return "The requested page is too large.";
        }

        return null;
    }
}
