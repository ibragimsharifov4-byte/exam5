using Domain.interfaces;
using Domain.Common;
using Domain.Models;
using Domain.Filters;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class RoomRepository(AppDbContext appDbContext) : IRoomRepository
{
    private AppDbContext _context = appDbContext;

    public async Task<bool> AddRoom(Room room)
    {
        _context.Rooms.Add(room);
        var res = await _context.SaveChangesAsync();
        return res > 0;
    }

    public async Task<bool> DeleteRoom(int id)
    {
        var room = await _context.Rooms.FirstOrDefaultAsync(x => x.Id == id);
        if (room == null)
            return false;

        _context.Rooms.Remove(room);
        var res = await _context.SaveChangesAsync();
        return res > 0;
    }

    public async Task<PagedResult<Room>> GetRooms(RoomFilter filter)
    {
        var rooms = _context.Rooms.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.Name))
            rooms = rooms.Where(x => x.Name.ToLower().Contains(filter.Name.ToLower()));
        if (filter.IsActive.HasValue)
            rooms = rooms.Where(x => x.IsActive == filter.IsActive.Value);

        var totalRecords = await rooms.CountAsync();
        var items = await rooms
            .OrderBy(x => x.Id)
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync();

        return new PagedResult<Room> { Items = items, TotalRecords = totalRecords };
    }

    public async Task<Room?> GetRoom(int id)
    {
        return await _context.Rooms.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<bool> UpdateRoom(Room room)
    {
        var existing = await _context.Rooms.FirstOrDefaultAsync(x => x.Id == room.Id);
        if (existing == null)
            return false;

        existing.Name = room.Name;
        existing.IsActive = room.IsActive;
        var res = await _context.SaveChangesAsync();
        return res > 0;
    }
}
