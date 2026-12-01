using System.Net;
using Domain.interfaces;
using Application.DTOs.RoomDtos;
using Application.interfaces;
using Application.Responses;
using Domain.Models;
using Domain.Filters;

namespace Application.Services;

public class RoomService(IRoomRepository roomRepository) : IRoomService
{
    private IRoomRepository _repository = roomRepository;

    public async Task<ApiResponse<bool>> AddRoom(CreateRoomDto dto)
    {
        var model = new Room
        {
            Name = dto.Name,
            IsActive = dto.IsActive
        };
        var res = await _repository.AddRoom(model);
        return res
        ? new ApiResponse<bool>(HttpStatusCode.OK, "Added!", true)
        : new ApiResponse<bool>(HttpStatusCode.InternalServerError, "Not Added!", false);
    }

    public async Task<ApiResponse<bool>> DeleteRoom(int id)
    {
        var res = await _repository.DeleteRoom(id);
        return res
        ? new ApiResponse<bool>(HttpStatusCode.OK, "Deleted!", true)
        : new ApiResponse<bool>(HttpStatusCode.NotFound, "Not Found!", false);
    }

    public async Task<PageResponse<List<RoomDto>>> GetRooms(RoomFilter filter)
    {
        filter.PageNumber = filter.PageNumber < 1 ? 1 : filter.PageNumber;
        filter.PageSize = filter.PageSize < 1 ? 10 : filter.PageSize;
        filter.PageSize = filter.PageSize > 100 ? 100 : filter.PageSize;

        var (res, totalRecords) = await _repository.GetRooms(filter);
        var items = new List<RoomDto>();
        foreach (var x in res)
        {
            items.Add(new RoomDto
            {
                Id = x.Id,
                Name = x.Name,
                IsActive = x.IsActive
            });
        }

        return new PageResponse<List<RoomDto>>
        {
            StatusCode = HttpStatusCode.OK,
            Message = "List of Rooms!",
            Data = items,
            PageNumber = filter.PageNumber,
            PageSize = filter.PageSize,
            TotalRecords = totalRecords,
            TotalPages = (int)Math.Ceiling((double)totalRecords / filter.PageSize)
        };
    }

    public async Task<ApiResponse<RoomByIdDto?>> GetRoom(int id)
    {
        var res = await _repository.GetRoom(id);
        if (res == null)
            return new ApiResponse<RoomByIdDto?>(HttpStatusCode.NotFound, "Not Found!", null);

        var dto = new RoomByIdDto
        {
            Id = res.Id,
                Name = res.Name,
                IsActive = res.IsActive
        };
        return new ApiResponse<RoomByIdDto?>(HttpStatusCode.OK, "Found!", dto);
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
}
