using Domain.Models;
using Domain.Filters;

namespace Domain.interfaces;

public interface IPatientRepository
{
    Task<(List<Patient> Items, int TotalRecords)> GetPatients(PatientFilter filter);
    Task<Patient?> GetPatient(int id);
    Task<bool> AddPatient(Patient patient);
    Task<bool> UpdatePatient(Patient patient);
    Task<bool> DeletePatient(int id);
}
