using Application.interfaces;
using Application.DTOs.RoomDtos;
using Application.Responses;
using Asp.Versioning;
using Domain.Filters;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class RoomController(IRoomService roomService) : ControllerBase
{
    private readonly IRoomService _service = roomService;

    [HttpGet]
    public async Task<PagedApiResponse<List<RoomDto>>> GetRooms([FromQuery] RoomFilter filter)
    {
        return await _service.GetRooms(filter);
    }

    [HttpGet("{id:int}")]
    public async Task<ApiResponse<RoomByIdDto?>> GetRoom(int id)
    {
        return await _service.GetRoom(id);
    }

    [HttpPost]
    public async Task<ApiResponse<bool>> AddRoom([FromBody] CreateRoomDto dto)
    {
        return await _service.AddRoom(dto);
    }

    [HttpDelete("{id:int}")]
    public async Task<ApiResponse<bool>> DeleteRoom(int id)
    {
        return await _service.DeleteRoom(id);
    }

    [HttpPut("{id:int}")]
    public async Task<ApiResponse<bool>> UpdateRoom(int id, [FromBody] UpdateRoomDto dto)
    {
        return await _service.UpdateRoom(id, dto);
    }
}
