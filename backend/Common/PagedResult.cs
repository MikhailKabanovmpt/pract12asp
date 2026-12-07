namespace OnlineStoreApi.Common;


public class PagedResult<T>
{
    public PagedResult(List<T> items, int totalCount)
    {
        Items = items;
        TotalCount = totalCount;
    }

    public List<T> Items { get; }
    public int TotalCount { get; }
}
