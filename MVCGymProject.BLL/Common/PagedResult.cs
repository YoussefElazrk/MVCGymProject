namespace MVCGymProject.BLL.Common;

/// <summary>How many rows a list page shows at a time.</summary>
public static class PagingDefaults
{
    public const int PageSize = 10;
}

/// <summary>The pager partial only needs these numbers, whatever the item type is.</summary>
public interface IPagedResult
{
    int Page { get; }
    int PageSize { get; }
    int TotalCount { get; }
    int TotalPages { get; }
    int FirstItemNumber { get; }
    int LastItemNumber { get; }
    bool HasPrevious { get; }
    bool HasNext { get; }
}

/// <summary>One page of a list plus the counts the pager and the footer need.</summary>
public class PagedResult<T> : IPagedResult
{
    public IReadOnlyList<T> Items { get; init; } = [];
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = PagingDefaults.PageSize;
    public int TotalCount { get; init; }

    public int TotalPages => PageSize <= 0 ? 1 : Math.Max(1, (int)Math.Ceiling(TotalCount / (double)PageSize));
    public bool HasPrevious => Page > 1;
    public bool HasNext => Page < TotalPages;
    public int FirstItemNumber => TotalCount == 0 ? 0 : ((Page - 1) * PageSize) + 1;
    public int LastItemNumber => Math.Min(Page * PageSize, TotalCount);

    /// <summary>Cuts the already filtered list down to the requested page.</summary>
    public static PagedResult<T> Create(IEnumerable<T> source, int page, int pageSize)
    {
        var all = source as IReadOnlyList<T> ?? source.ToList();
        var size = pageSize < 1 ? PagingDefaults.PageSize : pageSize;
        var totalPages = Math.Max(1, (int)Math.Ceiling(all.Count / (double)size));
        var safePage = Math.Clamp(page, 1, totalPages);

        return new PagedResult<T>
        {
            Items = all.Skip((safePage - 1) * size).Take(size).ToList(),
            Page = safePage,
            PageSize = size,
            TotalCount = all.Count
        };
    }
}
