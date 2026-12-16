using Microsoft.EntityFrameworkCore;
using PlesniStudioBLL.DTOs;
using PlesniStudioDAL.Data;
using PlesniStudioDAL.Entities;

namespace PlesniStudioBLL.Services;

public class PlesniStilService
{
    private readonly PlesniStudioDbContext _context;

    public PlesniStilService(PlesniStudioDbContext context)
    {
        _context = context;
    }

    public async Task<List<PlesniStilDto>> GetAllAsync()
    {
        return await _context.PlesniStilovi
            .Include(s => s.Grupe)
            .OrderBy(s => s.Naziv)
            .Select(s => new PlesniStilDto
            {
                Id = s.Id,
                Naziv = s.Naziv,
                Opis = s.Opis,
                Aktivan = s.Aktivan,
                BrojGrupa = s.Grupe.Count
            })
            .ToListAsync();
    }

    public async Task<PlesniStilDto?> GetByIdAsync(int id)
    {
        return await _context.PlesniStilovi
            .Include(s => s.Grupe)
            .Where(s => s.Id == id)
            .Select(s => new PlesniStilDto
            {
                Id = s.Id,
                Naziv = s.Naziv,
                Opis = s.Opis,
                Aktivan = s.Aktivan,
                BrojGrupa = s.Grupe.Count
            })
            .FirstOrDefaultAsync();
    }

    public async Task<(bool Ok, string? Error)> CreateAsync(PlesniStilDto dto)
    {
        var naziv = (dto.Naziv ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(naziv))
            return (false, "Naziv plesnog stila je obavezan.");

        bool duplicate = await _context.PlesniStilovi
            .AnyAsync(s => s.Naziv.ToLower() == naziv.ToLower());
        if (duplicate)
            return (false, "Plesni stil sa tim nazivom već postoji.");

        var stil = new PlesniStil
        {
            Naziv = naziv,
            Opis = string.IsNullOrWhiteSpace(dto.Opis) ? null : dto.Opis.Trim(),
            Aktivan = dto.Aktivan
        };

        _context.PlesniStilovi.Add(stil);
        await _context.SaveChangesAsync();
        return (true, null);
    }

    public async Task<(bool Ok, string? Error)> UpdateAsync(PlesniStilDto dto)
    {
        var existing = await _context.PlesniStilovi.FindAsync(dto.Id);
        if (existing is null)
            return (false, "Plesni stil nije pronađen.");

        var naziv = (dto.Naziv ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(naziv))
            return (false, "Naziv plesnog stila je obavezan.");

        bool duplicate = await _context.PlesniStilovi
            .AnyAsync(s => s.Id != dto.Id && s.Naziv.ToLower() == naziv.ToLower());
        if (duplicate)
            return (false, "Drugi plesni stil već koristi taj naziv.");

        existing.Naziv = naziv;
        existing.Opis = string.IsNullOrWhiteSpace(dto.Opis) ? null : dto.Opis.Trim();
        existing.Aktivan = dto.Aktivan;

        await _context.SaveChangesAsync();
        return (true, null);
    }

    public async Task<(bool Ok, string? Error)> DeleteAsync(int id)
    {
        var stil = await _context.PlesniStilovi
            .Include(s => s.Grupe)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (stil is null)
            return (false, "Plesni stil nije pronađen.");

        if (stil.Grupe.Any())
            return (false, "Nije moguće obrisati plesni stil jer postoje grupe povezane sa njim.");

        _context.PlesniStilovi.Remove(stil);
        await _context.SaveChangesAsync();
        return (true, null);
    }
}