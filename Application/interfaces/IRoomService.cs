using Application.Responses;
using Application.DTOs.RoomDtos;
using Domain.Filters;

namespace Application.interfaces;

public interface IRoomService
{
    Task<PagedApiResponse<List<RoomDto>>> GetRooms(RoomFilter filter);
    Task<ApiResponse<RoomByIdDto?>> GetRoom(int id);
    Task<ApiResponse<bool>> AddRoom(CreateRoomDto dto);
    Task<ApiResponse<bool>> UpdateRoom(int id, UpdateRoomDto dto);
    Task<ApiResponse<bool>> DeleteRoom(int id);
}
