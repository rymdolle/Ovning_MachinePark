namespace MachinePark.Application.Dto;

public record PagedResultDto<T>
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public int Count { get; set; }
    public int Total { get; set; }
    public IEnumerable<T> Items { get; set; } = [];
}
