using Microsoft.EntityFrameworkCore;
using PlesniStudioDAL.Data;
using PlesniStudioDAL.Entities;

namespace PlesniStudioBLL.Services;

public class PlesniStilService
{
    private readonly PlesniStudioDbContext _context;

    public PlesniStilService (PlesniStudioDbContext context)
    {
        _context = context;
    }

    public async Task<List<PlesniStil>> GetAllAsync()
    {
        return await _context.PlesniStilovi
            .Include(s=>s.Grupe)
            .OrderBy(s => s.Naziv)
            .ToListAsync();
    }

    public async Task<PlesniStil?> GetByIdAsync (int id) 
    {
        return await _context.PlesniStilovi
            .Include(s=>s.Grupe)
            .FirstOrDefaultAsync(s=>s.Id == id);
    }
     public async Task<(bool Ok, string? Error)> CreateAsync(PlesniStil stil)
    {
        stil.Naziv = stil.Naziv.Trim();

        if (string.IsNullOrWhiteSpace(stil.Naziv))
            return (false, "Naziv plesnog stila je obavezan.");

        bool exists = await _context.PlesniStilovi
            .AnyAsync (s=>s.Naziv.ToLower()==stil.Naziv.ToLower());

        if (exists)
            return (false, "Plesni stil sa tim nazivom već postoji.");

        _context.PlesniStilovi.Add(stil);
        await _context.SaveChangesAsync();
        return (true, null);
    }

    public async Task<(bool Ok, string? Error)> UpdateAsync(PlesniStil stil)
    { 
        var existing = await _context.PlesniStilovi.FindAsync(stil.Id);
        if (existing is null)
            return (false, "Plesni stil nije pronađen.");

        stil.Naziv = stil.Naziv.Trim();
        if (string.IsNullOrWhiteSpace(stil.Naziv))
            return (false, "Naziv plesnog stila je obavezan.");

        bool duplicate = await _context.PlesniStilovi
            .AnyAsync(s => s.Id != stil.Id && s.Naziv.ToLower() == stil.Naziv.ToLower());
        if (duplicate)
            return (false, "Drugi plesni stil već koristi taj naziv.");

        existing.Naziv = stil.Naziv;
        existing.Opis = string.IsNullOrWhiteSpace(stil.Opis) ? null : stil.Opis.Trim();

        await _context.SaveChangesAsync();
        return (true, null);
    }
    public async Task<(bool Ok, string? Error)>DeleteAsync(int id)
    {
        var stil = await _context.PlesniStilovi
            .Include(s=>s.Grupe)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (stil is null)
            return (false, "Plesni stil nije pronađen.");

        if (stil.Grupe.Any())
            return (false, "Nije moguće obrisati plesni stil jer već ima formirane grupe.");

        _context.PlesniStilovi.Remove(stil);
        await _context.SaveChangesAsync();
        return (true, null);
    }
}