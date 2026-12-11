using Domain.Common;
using Domain.Models;
using Domain.Filters;

namespace Domain.interfaces;

public interface IRoomRepository
{
    Task<PagedResult<Room>> GetRooms(RoomFilter filter);
    Task<Room?> GetRoom(int id);
    Task<bool> AddRoom(Room room);
    Task<bool> UpdateRoom(Room room);
    Task<bool> DeleteRoom(int id);
}
