using Domain.interfaces;
using Domain.Models;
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

    public async Task<List<Patient>> GetAllPatients()
    {
        return await _context.Patients.ToListAsync();
    }

    public async Task<Patient> GetPatient(int id)
    {
        var patient = await _context.Patients.FirstOrDefaultAsync(x => x.Id == id);
        return patient!;
    }

    public async Task<bool> UpdatePatient(Patient patient, int id)
    {
        var existing = await _context.Patients.FirstOrDefaultAsync(x => x.Id == id);
        if (existing == null)
            return false;

        existing.Fullname = patient.Fullname;
        existing.Phone = patient.Phone;
        existing.BirthDate = patient.BirthDate;
        existing.IsActive = patient.IsActive;
        existing.CreateDat = patient.CreateDat;
        var res = await _context.SaveChangesAsync();
        return res > 0;
    }
}
