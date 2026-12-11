using System.Net;
using Domain.interfaces;
using Application.DTOs.RoomDtos;
using Application.interfaces;
using Application.Responses;
using Domain.Models;
using Domain.Filters;
using Microsoft.Extensions.Caching.Memory;

namespace Application.Services;

public class RoomService(IRoomRepository roomRepository, IMemoryCache cache) : IRoomService
{
    private readonly IMemoryCache _cache = cache;
    private readonly IRoomRepository _repository = roomRepository;

    public async Task<PagedApiResponse<List<RoomDto>>> GetRooms(RoomFilter filter)
    {
        var key = $"rooms_{filter.Name}_{filter.IsActive}_{filter.PageNumber}_{filter.PageSize}";
        if (_cache.TryGetValue(key, out PagedApiResponse<List<RoomDto>>? cached))
            return cached!;

        var res = await _repository.GetRooms(filter);
        var dtos = res.Items.Select(x => new RoomDto
        {
            Id = x.Id,
            Name = x.Name,
            IsActive = x.IsActive
        }).ToList();

        var response = new PagedApiResponse<List<RoomDto>>(HttpStatusCode.OK, "List of Rooms!", dtos, res.TotalRecords, filter.PageNumber, filter.PageSize);
        _cache.Set(key, response, TimeSpan.FromMinutes(5));
        return response;
    }

    public async Task<ApiResponse<RoomByIdDto?>> GetRoom(int id)
    {
        var key = $"room_{id}";
        if (_cache.TryGetValue(key, out ApiResponse<RoomByIdDto?>? cached))
            return cached!;

        var res = await _repository.GetRoom(id);
        if (res == null)
            return new ApiResponse<RoomByIdDto?>(HttpStatusCode.NotFound, "Not Found!", null);

        var dto = new RoomByIdDto
        {
            Id = res.Id,
            Name = res.Name,
            IsActive = res.IsActive
        };
        var response = new ApiResponse<RoomByIdDto?>(HttpStatusCode.OK, "Found!", dto);
        _cache.Set(key, response, TimeSpan.FromMinutes(5));
        return response;
    }

    public async Task<ApiResponse<bool>> AddRoom(CreateRoomDto dto)
    {
        var model = new Room
        {
            Name = dto.Name,
            IsActive = dto.IsActive
        };
        var res = await _repository.AddRoom(model);
        return res
        ? new ApiResponse<bool>(HttpStatusCode.Created, "Added!", true)
        : new ApiResponse<bool>(HttpStatusCode.BadRequest, "Not Added!", false);
    }

    public async Task<ApiResponse<bool>> UpdateRoom(int id, UpdateRoomDto dto)
    {
        var model = new Room
        {
            Id = id,
            Name = dto.Name,
            IsActive = dto.IsActive
        };
        var res = await _repository.UpdateRoom(model);
        return res
        ? new ApiResponse<bool>(HttpStatusCode.OK, "Updated!", true)
        : new ApiResponse<bool>(HttpStatusCode.NotFound, "Not Updated!", false);
    }

    public async Task<ApiResponse<bool>> DeleteRoom(int id)
    {
        var res = await _repository.DeleteRoom(id);
        return res
        ? new ApiResponse<bool>(HttpStatusCode.OK, "Deleted!", true)
        : new ApiResponse<bool>(HttpStatusCode.NotFound, "Not Found!", false);
    }
}
