namespace Domain.Filters;

public class DoctorFilter : PaginationFilter
{
    public string? Fullname { get; set; }
    public string? Specialty { get; set; }
    public bool? IsActive { get; set; }
    public DateTime? HiredFrom { get; set; }
    public DateTime? HiredTo { get; set; }
}
