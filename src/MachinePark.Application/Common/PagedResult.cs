namespace MachinePark.Application.Common;

public record PagedResult<T>
{
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int Count { get; set; }
    public int Total { get; set; }
    public IReadOnlyList<T> Items { get; set; } = [];
}
