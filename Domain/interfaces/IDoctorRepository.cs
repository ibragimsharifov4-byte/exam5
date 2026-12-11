using Domain.Common;
using Domain.Models;
using Domain.Filters;

namespace Domain.interfaces;

public interface IDoctorRepository
{
    Task<PagedResult<Doctor>> GetDoctors(DoctorFilter filter);
    Task<Doctor?> GetDoctor(int id);
    Task<bool> AddDoctor(Doctor doctor);
    Task<bool> UpdateDoctor(Doctor doctor);
    Task<bool> DeleteDoctor(int id);
}
