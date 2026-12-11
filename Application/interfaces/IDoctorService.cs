using Application.Responses;
using Application.DTOs.DoctorDtos;
using Domain.Filters;

namespace Application.interfaces;

public interface IDoctorService
{
    Task<PagedApiResponse<List<DoctorDto>>> GetDoctors(DoctorFilter filter);
    Task<ApiResponse<DoctorByIdDto?>> GetDoctor(int id);
    Task<ApiResponse<bool>> AddDoctor(CreateDoctorDto dto);
    Task<ApiResponse<bool>> UpdateDoctor(int id, UpdateDoctorDto dto);
    Task<ApiResponse<bool>> DeleteDoctor(int id);
}
