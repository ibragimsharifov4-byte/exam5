using Domain.Common;
using Domain.Models;
using Domain.Filters;

namespace Domain.interfaces;

public interface IPatientRepository
{
    Task<PagedResult<Patient>> GetPatients(PatientFilter filter);
    Task<Patient?> GetPatient(int id);
    Task<bool> AddPatient(Patient patient);
    Task<bool> UpdatePatient(Patient patient);
    Task<bool> DeletePatient(int id);
}
