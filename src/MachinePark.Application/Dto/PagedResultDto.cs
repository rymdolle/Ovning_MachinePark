namespace MachinePark.Application.Dto;

public record PagedResultDto<T>
{
    public int Offset { get; set; }
    public int Count { get; set; }
    public int Total { get; set; }
    public IEnumerable<T> Items { get; set; } = [];
}
