using Application.interfaces;
using Application.DTOs.DoctorDtos;
using Application.Responses;
using Asp.Versioning;
using Domain.Filters;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class DoctorController(IDoctorService doctorService) : ControllerBase
{
    private readonly IDoctorService _service = doctorService;

    [HttpGet]
    public async Task<PagedApiResponse<List<DoctorDto>>> GetDoctors([FromQuery] DoctorFilter filter)
    {
        return await _service.GetDoctors(filter);
    }

    [HttpGet("{id:int}")]
    public async Task<ApiResponse<DoctorByIdDto?>> GetDoctor(int id)
    {
        return await _service.GetDoctor(id);
    }

    [HttpPost]
    public async Task<ApiResponse<bool>> AddDoctor([FromBody] CreateDoctorDto dto)
    {
        return await _service.AddDoctor(dto);
    }

    [HttpDelete("{id:int}")]
    public async Task<ApiResponse<bool>> DeleteDoctor(int id)
    {
        return await _service.DeleteDoctor(id);
    }

    [HttpPut("{id:int}")]
    public async Task<ApiResponse<bool>> UpdateDoctor(int id, [FromBody] UpdateDoctorDto dto)
    {
        return await _service.UpdateDoctor(id, dto);
    }
}
