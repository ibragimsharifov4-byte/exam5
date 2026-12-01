namespace Application.DTOs.DoctorDtos;

public class UpdateDoctorDto
{
    public string Fullname { get; set; } = null!;
    public string Specialty { get; set; } = null!;
    public bool IsActive { get; set; }
    public DateTime Hiredat { get; set; }
}
