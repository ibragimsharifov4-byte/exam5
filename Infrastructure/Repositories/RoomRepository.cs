using Domain.interfaces;
using Domain.Models;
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

    public async Task<List<Room>> GetAllRooms()
    {
        return await _context.Rooms.ToListAsync();
    }

    public async Task<Room> GetRoom(int id)
    {
        var room = await _context.Rooms.FirstOrDefaultAsync(x => x.Id == id);
        return room!;
    }

    public async Task<bool> UpdateRoom(Room room, int id)
    {
        var existing = await _context.Rooms.FirstOrDefaultAsync(x => x.Id == id);
        if (existing == null)
            return false;

        existing.Name = room.Name;
        existing.IsActive = room.IsActive;
        var res = await _context.SaveChangesAsync();
        return res > 0;
    }
}
