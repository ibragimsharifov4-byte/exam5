namespace Domain.Filters;

public class DoctorFilter
{
    public string? Fullname { get; set; }
    public string? Specialty { get; set; }
    public bool? IsActive { get; set; }
    public DateTime? HiredFrom { get; set; }
    public DateTime? HiredTo { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
