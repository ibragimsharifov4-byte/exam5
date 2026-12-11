using System.Net;
using Domain.interfaces;
using Application.DTOs.PatientDtos;
using Application.interfaces;
using Application.Responses;
using Domain.Models;
using Domain.Filters;
using Microsoft.Extensions.Caching.Memory;

namespace Application.Services;

public class PatientService(IPatientRepository patientRepository, IMemoryCache cache) : IPatientService
{
    private readonly IMemoryCache _cache = cache;
    private readonly IPatientRepository _repository = patientRepository;

    public async Task<PagedApiResponse<List<PatientDto>>> GetPatients(PatientFilter filter)
    {
        var key = $"patients_{filter.Fullname}_{filter.Phone}_{filter.BirthDate}_{filter.IsActive}_{filter.CreatedFrom}_{filter.CreatedTo}_{filter.PageNumber}_{filter.PageSize}";
        if (_cache.TryGetValue(key, out PagedApiResponse<List<PatientDto>>? cached))
            return cached!;

        var res = await _repository.GetPatients(filter);
        var dtos = res.Items.Select(x => new PatientDto
        {
            Id = x.Id,
            Fullname = x.Fullname,
            Phone = x.Phone,
            BirthDate = x.BirthDate,
            IsActive = x.IsActive,
            CreateDat = x.CreateDat
        }).ToList();

        var response = new PagedApiResponse<List<PatientDto>>(HttpStatusCode.OK, "List of Patients!", dtos, res.TotalRecords, filter.PageNumber, filter.PageSize);
        _cache.Set(key, response, TimeSpan.FromMinutes(5));
        return response;
    }

    public async Task<ApiResponse<PatientByIdDto?>> GetPatient(int id)
    {
        var key = $"patient_{id}";
        if (_cache.TryGetValue(key, out ApiResponse<PatientByIdDto?>? cached))
            return cached!;

        var res = await _repository.GetPatient(id);
        if (res == null)
            return new ApiResponse<PatientByIdDto?>(HttpStatusCode.NotFound, "Not Found!", null);

        var dto = new PatientByIdDto
        {
            Id = res.Id,
            Fullname = res.Fullname,
            Phone = res.Phone,
            BirthDate = res.BirthDate,
            IsActive = res.IsActive,
            CreateDat = res.CreateDat
        };
        var response = new ApiResponse<PatientByIdDto?>(HttpStatusCode.OK, "Found!", dto);
        _cache.Set(key, response, TimeSpan.FromMinutes(5));
        return response;
    }

    public async Task<ApiResponse<bool>> AddPatient(CreatePatientDto dto)
    {
        var model = new Patient
        {
            Fullname = dto.Fullname,
            Phone = dto.Phone,
            BirthDate = dto.BirthDate,
            IsActive = dto.IsActive
        };
        var res = await _repository.AddPatient(model);
        return res
        ? new ApiResponse<bool>(HttpStatusCode.Created, "Added!", true)
        : new ApiResponse<bool>(HttpStatusCode.BadRequest, "Not Added!", false);
    }

    public async Task<ApiResponse<bool>> UpdatePatient(int id, UpdatePatientDto dto)
    {
        var model = new Patient
        {
            Id = id,
            Fullname = dto.Fullname,
            Phone = dto.Phone,
            BirthDate = dto.BirthDate,
            IsActive = dto.IsActive
        };
        var res = await _repository.UpdatePatient(model);
        return res
        ? new ApiResponse<bool>(HttpStatusCode.OK, "Updated!", true)
        : new ApiResponse<bool>(HttpStatusCode.NotFound, "Not Updated!", false);
    }

    public async Task<ApiResponse<bool>> DeletePatient(int id)
    {
        var res = await _repository.DeletePatient(id);
        return res
        ? new ApiResponse<bool>(HttpStatusCode.OK, "Deleted!", true)
        : new ApiResponse<bool>(HttpStatusCode.NotFound, "Not Found!", false);
    }
}
