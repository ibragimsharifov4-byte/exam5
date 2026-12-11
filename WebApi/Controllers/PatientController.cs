using Application.interfaces;
using Application.DTOs.PatientDtos;
using Application.Responses;
using Asp.Versioning;
using Domain.Filters;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class PatientController(IPatientService patientService) : ControllerBase
{
    private readonly IPatientService _service = patientService;

    [HttpGet]
    public async Task<PagedApiResponse<List<PatientDto>>> GetPatients([FromQuery] PatientFilter filter)
    {
        return await _service.GetPatients(filter);
    }

    [HttpGet("{id:int}")]
    public async Task<ApiResponse<PatientByIdDto?>> GetPatient(int id)
    {
        return await _service.GetPatient(id);
    }

    [HttpPost]
    public async Task<ApiResponse<bool>> AddPatient([FromBody] CreatePatientDto dto)
    {
        return await _service.AddPatient(dto);
    }

    [HttpDelete("{id:int}")]
    public async Task<ApiResponse<bool>> DeletePatient(int id)
    {
        return await _service.DeletePatient(id);
    }

    [HttpPut("{id:int}")]
    public async Task<ApiResponse<bool>> UpdatePatient(int id, [FromBody] UpdatePatientDto dto)
    {
        return await _service.UpdatePatient(id, dto);
    }
}
