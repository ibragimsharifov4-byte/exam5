using Domain.interfaces;
using Domain.Common;
using Domain.Models;
using Domain.Filters;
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

    public async Task<PagedResult<Doctor>> GetDoctors(DoctorFilter filter)
    {
        var doctors = _context.Doctors.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.Fullname))
            doctors = doctors.Where(x => x.Fullname.ToLower().Contains(filter.Fullname.ToLower()));
        if (!string.IsNullOrWhiteSpace(filter.Specialty))
            doctors = doctors.Where(x => x.Specialty.ToLower().Contains(filter.Specialty.ToLower()));
        if (filter.IsActive.HasValue)
            doctors = doctors.Where(x => x.IsActive == filter.IsActive.Value);
        if (filter.HiredFrom.HasValue)
            doctors = doctors.Where(x => x.Hiredat >= filter.HiredFrom.Value);
        if (filter.HiredTo.HasValue)
            doctors = doctors.Where(x => x.Hiredat <= filter.HiredTo.Value);

        var totalRecords = await doctors.CountAsync();
        var items = await doctors
            .OrderBy(x => x.Id)
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync();

        return new PagedResult<Doctor> { Items = items, TotalRecords = totalRecords };
    }

    public async Task<Doctor?> GetDoctor(int id)
    {
        return await _context.Doctors.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<bool> UpdateDoctor(Doctor doctor)
    {
        var existing = await _context.Doctors.FirstOrDefaultAsync(x => x.Id == doctor.Id);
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
