using Domain.interfaces;
using Domain.Common;
using Domain.Models;
using Domain.Filters;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class PatientRepository(AppDbContext appDbContext) : IPatientRepository
{
    private AppDbContext _context = appDbContext;

    public async Task<bool> AddPatient(Patient patient)
    {
        _context.Patients.Add(patient);
        var res = await _context.SaveChangesAsync();
        return res > 0;
    }

    public async Task<bool> DeletePatient(int id)
    {
        var patient = await _context.Patients.FirstOrDefaultAsync(x => x.Id == id);
        if (patient == null)
            return false;

        _context.Patients.Remove(patient);
        var res = await _context.SaveChangesAsync();
        return res > 0;
    }

    public async Task<PagedResult<Patient>> GetPatients(PatientFilter filter)
    {
        var patients = _context.Patients.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.Fullname))
            patients = patients.Where(x => x.Fullname.ToLower().Contains(filter.Fullname.ToLower()));
        if (!string.IsNullOrWhiteSpace(filter.Phone))
            patients = patients.Where(x => x.Phone.Contains(filter.Phone));
        if (filter.BirthDate.HasValue)
            patients = patients.Where(x => x.BirthDate.Date == filter.BirthDate.Value.Date);
        if (filter.IsActive.HasValue)
            patients = patients.Where(x => x.IsActive == filter.IsActive.Value);
        if (filter.CreatedFrom.HasValue)
            patients = patients.Where(x => x.CreateDat >= filter.CreatedFrom.Value);
        if (filter.CreatedTo.HasValue)
            patients = patients.Where(x => x.CreateDat <= filter.CreatedTo.Value);

        var totalRecords = await patients.CountAsync();
        var items = await patients
            .OrderBy(x => x.Id)
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync();

        return new PagedResult<Patient> { Items = items, TotalRecords = totalRecords };
    }

    public async Task<Patient?> GetPatient(int id)
    {
        return await _context.Patients.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<bool> UpdatePatient(Patient patient)
    {
        var existing = await _context.Patients.FirstOrDefaultAsync(x => x.Id == patient.Id);
        if (existing == null)
            return false;

        existing.Fullname = patient.Fullname;
        existing.Phone = patient.Phone;
        existing.BirthDate = patient.BirthDate;
        existing.IsActive = patient.IsActive;
        var res = await _context.SaveChangesAsync();
        return res > 0;
    }
}
