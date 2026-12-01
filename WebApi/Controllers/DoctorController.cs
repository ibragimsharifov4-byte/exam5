using Application.interfaces;
using Application.DTOs.DoctorDtos;
using Application.Responses;
using Domain.Filters;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DoctorController(IDoctorService doctorService) : ControllerBase
{
    private IDoctorService _service = doctorService;

    [HttpGet]
    public async Task<PageResponse<List<DoctorDto>>> GetDoctors([FromQuery] DoctorFilter filter)
    {
        return await _service.GetDoctors(filter);
    }

    [HttpGet("{id:int}")]
    public async Task<ApiResponse<DoctorByIdDto?>> GetDoctor(int id)
    {
        return await _service.GetDoctor(id);
    }

    [HttpPost]
    public async Task<ApiResponse<bool>> AddDoctor(CreateDoctorDto dto)
    {
        return await _service.AddDoctor(dto);
    }

    [HttpDelete("{id:int}")]
    public async Task<ApiResponse<bool>> DeleteDoctor(int id)
    {
        return await _service.DeleteDoctor(id);
    }

    [HttpPut("{id:int}")]
    public async Task<ApiResponse<bool>> UpdateDoctor(int id, UpdateDoctorDto dto)
    {
        return await _service.UpdateDoctor(id, dto);
    }
}
