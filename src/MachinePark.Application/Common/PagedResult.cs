namespace MachinePark.Application.Common;

public record PagedResult<T>
{
    public int Offset { get; set; }
    public int Count { get; set; }
    public int Total { get; set; }
    public IReadOnlyList<T> Items { get; set; } = [];
}
