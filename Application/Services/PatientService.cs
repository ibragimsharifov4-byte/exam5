using System.Net;
using Domain.interfaces;
using Application.DTOs.PatientDtos;
using Application.interfaces;
using Application.Responses;
using Domain.Models;
using Domain.Filters;

namespace Application.Services;

public class PatientService(IPatientRepository patientRepository) : IPatientService
{
    private IPatientRepository _repository = patientRepository;

    public async Task<ApiResponse<bool>> AddPatient(CreatePatientDto dto)
    {
        var model = new Patient
        {
            Fullname = dto.Fullname,
            Phone = dto.Phone,
            BirthDate = dto.BirthDate,
            IsActive = dto.IsActive,
            CreateDat = dto.CreateDat
        };
        var res = await _repository.AddPatient(model);
        return res
        ? new ApiResponse<bool>(HttpStatusCode.OK, "Added!", true)
        : new ApiResponse<bool>(HttpStatusCode.InternalServerError, "Not Added!", false);
    }

    public async Task<ApiResponse<bool>> DeletePatient(int id)
    {
        var res = await _repository.DeletePatient(id);
        return res
        ? new ApiResponse<bool>(HttpStatusCode.OK, "Deleted!", true)
        : new ApiResponse<bool>(HttpStatusCode.NotFound, "Not Found!", false);
    }

    public async Task<PageResponse<List<PatientDto>>> GetPatients(PatientFilter filter)
    {
        filter.PageNumber = filter.PageNumber < 1 ? 1 : filter.PageNumber;
        filter.PageSize = filter.PageSize < 1 ? 10 : filter.PageSize;
        filter.PageSize = filter.PageSize > 100 ? 100 : filter.PageSize;

        var (res, totalRecords) = await _repository.GetPatients(filter);
        var items = new List<PatientDto>();
        foreach (var x in res)
        {
            items.Add(new PatientDto
            {
                Id = x.Id,
                Fullname = x.Fullname,
                Phone = x.Phone,
                BirthDate = x.BirthDate,
                IsActive = x.IsActive,
                CreateDat = x.CreateDat
            });
        }

        return new PageResponse<List<PatientDto>>
        {
            StatusCode = HttpStatusCode.OK,
            Message = "List of Patients!",
            Data = items,
            PageNumber = filter.PageNumber,
            PageSize = filter.PageSize,
            TotalRecords = totalRecords,
            TotalPages = (int)Math.Ceiling((double)totalRecords / filter.PageSize)
        };
    }

    public async Task<ApiResponse<PatientByIdDto?>> GetPatient(int id)
    {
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
        return new ApiResponse<PatientByIdDto?>(HttpStatusCode.OK, "Found!", dto);
    }

    public async Task<ApiResponse<bool>> UpdatePatient(int id, UpdatePatientDto dto)
    {
        var model = new Patient
        {
            Id = id,
            Fullname = dto.Fullname,
            Phone = dto.Phone,
            BirthDate = dto.BirthDate,
            IsActive = dto.IsActive,
            CreateDat = dto.CreateDat
        };
        var res = await _repository.UpdatePatient(model);
        return res
        ? new ApiResponse<bool>(HttpStatusCode.OK, "Updated!", true)
        : new ApiResponse<bool>(HttpStatusCode.NotFound, "Not Updated!", false);
    }
}
