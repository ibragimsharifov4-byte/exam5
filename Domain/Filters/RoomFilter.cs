namespace Domain.Filters;

public class RoomFilter : PaginationFilter
{
    public string? Name { get; set; }
    public bool? IsActive { get; set; }
}
