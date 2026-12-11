using Application.Responses;
using Application.DTOs.PatientDtos;
using Domain.Filters;

namespace Application.interfaces;

public interface IPatientService
{
    Task<PagedApiResponse<List<PatientDto>>> GetPatients(PatientFilter filter);
    Task<ApiResponse<PatientByIdDto?>> GetPatient(int id);
    Task<ApiResponse<bool>> AddPatient(CreatePatientDto dto);
    Task<ApiResponse<bool>> UpdatePatient(int id, UpdatePatientDto dto);
    Task<ApiResponse<bool>> DeletePatient(int id);
}
