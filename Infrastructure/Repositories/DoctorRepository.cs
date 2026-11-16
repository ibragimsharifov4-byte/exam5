using Domain.interfaces;
using Domain.Models;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class DoctorRepository(AppDbContext appDbContext) : IDoctorRepository
{
    private AppDbContext _context = appDbContext;

    public async Task<bool> AddDoctor(Doctor doctor)
    {
        _context.Doctors.Add(doctor);
        var res = await _context.SaveChangesAsync();
        return res > 0;
    }

    public async Task<bool> DeleteDoctor(int id)
    {
        var doctor = await _context.Doctors.FirstOrDefaultAsync(x => x.Id == id);
        if (doctor == null)
            return false;

        _context.Doctors.Remove(doctor);
        var res = await _context.SaveChangesAsync();
        return res > 0;
    }

    public async Task<List<Doctor>> GetAllDoctors()
    {
        return await _context.Doctors.ToListAsync();
    }

    public async Task<Doctor> GetDoctor(int id)
    {
        var doctor = await _context.Doctors.FirstOrDefaultAsync(x => x.Id == id);
        return doctor!;
    }

    public async Task<bool> UpdateDoctor(Doctor doctor, int id)
    {
        var existing = await _context.Doctors.FirstOrDefaultAsync(x => x.Id == id);
        if (existing == null)
            return false;

        existing.Fullname = doctor.Fullname;
        existing.Specialty = doctor.Specialty;
        existing.IsActive = doctor.IsActive;
        existing.Hiredat = doctor.Hiredat;
        var res = await _context.SaveChangesAsync();
        return res > 0;
    }
}
