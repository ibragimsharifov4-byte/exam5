using System.Net;
using Domain.interfaces;
using Application.DTOs.DoctorDtos;
using Application.interfaces;
using Application.Responses;
using Domain.Models;
using Domain.Filters;

namespace Application.Services;

public class DoctorService(IDoctorRepository doctorRepository) : IDoctorService
{
    private IDoctorRepository _repository = doctorRepository;

    public async Task<ApiResponse<bool>> AddDoctor(CreateDoctorDto dto)
    {
        var model = new Doctor
        {
            Fullname = dto.Fullname,
            Specialty = dto.Specialty,
            IsActive = dto.IsActive,
            Hiredat = dto.Hiredat
        };
        var res = await _repository.AddDoctor(model);
        return res
        ? new ApiResponse<bool>(HttpStatusCode.OK, "Added!", true)
        : new ApiResponse<bool>(HttpStatusCode.InternalServerError, "Not Added!", false);
    }

    public async Task<ApiResponse<bool>> DeleteDoctor(int id)
    {
        var res = await _repository.DeleteDoctor(id);
        return res
        ? new ApiResponse<bool>(HttpStatusCode.OK, "Deleted!", true)
        : new ApiResponse<bool>(HttpStatusCode.NotFound, "Not Found!", false);
    }

    public async Task<PageResponse<List<DoctorDto>>> GetDoctors(DoctorFilter filter)
    {
        filter.PageNumber = filter.PageNumber < 1 ? 1 : filter.PageNumber;
        filter.PageSize = filter.PageSize < 1 ? 10 : filter.PageSize;
        filter.PageSize = filter.PageSize > 100 ? 100 : filter.PageSize;

        var (res, totalRecords) = await _repository.GetDoctors(filter);
        var items = new List<DoctorDto>();
        foreach (var x in res)
        {
            items.Add(new DoctorDto
            {
                Id = x.Id,
                Fullname = x.Fullname,
                Specialty = x.Specialty,
                IsActive = x.IsActive,
                Hiredat = x.Hiredat
            });
        }

        return new PageResponse<List<DoctorDto>>
        {
            StatusCode = HttpStatusCode.OK,
            Message = "List of Doctors!",
            Data = items,
            PageNumber = filter.PageNumber,
            PageSize = filter.PageSize,
            TotalRecords = totalRecords,
            TotalPages = (int)Math.Ceiling((double)totalRecords / filter.PageSize)
        };
    }

    public async Task<ApiResponse<DoctorByIdDto?>> GetDoctor(int id)
    {
        var res = await _repository.GetDoctor(id);
        if (res == null)
            return new ApiResponse<DoctorByIdDto?>(HttpStatusCode.NotFound, "Not Found!", null);

        var dto = new DoctorByIdDto
        {
            Id = res.Id,
                Fullname = res.Fullname,
                Specialty = res.Specialty,
                IsActive = res.IsActive,
                Hiredat = res.Hiredat
        };
        return new ApiResponse<DoctorByIdDto?>(HttpStatusCode.OK, "Found!", dto);
    }

    public async Task<ApiResponse<bool>> UpdateDoctor(int id, UpdateDoctorDto dto)
    {
        var model = new Doctor
        {
            Id = id,
            Fullname = dto.Fullname,
            Specialty = dto.Specialty,
            IsActive = dto.IsActive,
            Hiredat = dto.Hiredat
        };
        var res = await _repository.UpdateDoctor(model);
        return res
        ? new ApiResponse<bool>(HttpStatusCode.OK, "Updated!", true)
        : new ApiResponse<bool>(HttpStatusCode.NotFound, "Not Updated!", false);
    }
}
