using System.Net;
using Domain.interfaces;
using Application.DTOs.DoctorDtos;
using Application.interfaces;
using Application.Responses;
using Domain.Models;
using Domain.Filters;
using Microsoft.Extensions.Caching.Memory;

namespace Application.Services;

public class DoctorService(IDoctorRepository doctorRepository, IMemoryCache cache) : IDoctorService
{
    private readonly IMemoryCache _cache = cache;
    private readonly IDoctorRepository _repository = doctorRepository;

    public async Task<PagedApiResponse<List<DoctorDto>>> GetDoctors(DoctorFilter filter)
    {
        var key = $"doctors_{filter.Fullname}_{filter.Specialty}_{filter.IsActive}_{filter.HiredFrom}_{filter.HiredTo}_{filter.PageNumber}_{filter.PageSize}";
        if (_cache.TryGetValue(key, out PagedApiResponse<List<DoctorDto>>? cached))
            return cached!;

        var res = await _repository.GetDoctors(filter);
        var dtos = res.Items.Select(x => new DoctorDto
        {
            Id = x.Id,
            Fullname = x.Fullname,
            Specialty = x.Specialty,
            IsActive = x.IsActive,
            Hiredat = x.Hiredat
        }).ToList();

        var response = new PagedApiResponse<List<DoctorDto>>(HttpStatusCode.OK, "List of Doctors!", dtos, res.TotalRecords, filter.PageNumber, filter.PageSize);
        _cache.Set(key, response, TimeSpan.FromMinutes(5));
        return response;
    }

    public async Task<ApiResponse<DoctorByIdDto?>> GetDoctor(int id)
    {
        var key = $"doctor_{id}";
        if (_cache.TryGetValue(key, out ApiResponse<DoctorByIdDto?>? cached))
            return cached!;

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
        var response = new ApiResponse<DoctorByIdDto?>(HttpStatusCode.OK, "Found!", dto);
        _cache.Set(key, response, TimeSpan.FromMinutes(5));
        return response;
    }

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
        ? new ApiResponse<bool>(HttpStatusCode.Created, "Added!", true)
        : new ApiResponse<bool>(HttpStatusCode.BadRequest, "Not Added!", false);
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

    public async Task<ApiResponse<bool>> DeleteDoctor(int id)
    {
        var res = await _repository.DeleteDoctor(id);
        return res
        ? new ApiResponse<bool>(HttpStatusCode.OK, "Deleted!", true)
        : new ApiResponse<bool>(HttpStatusCode.NotFound, "Not Found!", false);
    }
}
