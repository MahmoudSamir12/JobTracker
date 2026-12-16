namespace JobTracker.Web.Models;

public class PaginationViewModel
{
    public int CurrentPage { get; set; }
    public int TotalPages { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public bool HasPrevious => CurrentPage > 1;
    public bool HasNext => CurrentPage < TotalPages;

    public static PaginationViewModel Create(int totalCount, int page, int pageSize)
    {
        return new PaginationViewModel
        {
            TotalCount = totalCount,
            CurrentPage = page,
            PageSize = pageSize,
            TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
        };
    }
}

public class PagedViewModel<T>
{
    public List<T> Items { get; set; } = new();
    public PaginationViewModel Pagination { get; set; } = new();
}