namespace Domain.Filters;

public class PatientFilter
{
    public string? Fullname { get; set; }
    public string? Phone { get; set; }
    public DateTime? BirthDate { get; set; }
    public bool? IsActive { get; set; }
    public DateTime? CreatedFrom { get; set; }
    public DateTime? CreatedTo { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
