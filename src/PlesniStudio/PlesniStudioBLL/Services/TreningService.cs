using Microsoft.EntityFrameworkCore;
using PlesniStudioDAL.Data;
using PlesniStudioDAL.Entities;
using System.ComponentModel;
using System.Reflection;
using System.Security.AccessControl;

namespace PlesniStudioBLL.Services;

public class TreningService
{
    private readonly PlesniStudioDbContext _context;

    public TreningService(PlesniStudioDbContext context)
    {
        _context = context;
    }

    public async Task<List<Trening>> GetAllAsync()
    {
        return await _context.Treninzi
            .Include(t=>t.Grupa)
                .ThenInclude(g=>g.PlesniStil)
            .OrderByDescending(t=>t.DatumVremePocetka)
            .ToListAsync();
    }

    public async Task<List<Trening>> GetGrupaAsync(int grupaId)
    {
        return await _context.Treninzi
            .Include(t => t.Grupa)
            .Where(t => t.GrupaId == grupaId)
            .OrderBy(t => t.DatumVremePocetka)
            .ToListAsync();
    }

    public async Task<Trening?> GetByIdAsync(int id)
    {
        return await _context.Treninzi
            .Include(t => t.Grupa)
                .ThenInclude(g => g.PlesniStil)
            .Include(t => t.Prijave)
                .ThenInclude(p => p.Clan)
            .FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task<(bool Ok, string? Error)> CreateAsync(Trening trening)
    {
        bool grupaExists = await _context.Grupe.AnyAsync(g => g.Id == trening.GrupaId);
        if (!grupaExists)
            return (false, "Izabrana grupa ne postoji.");

        if (trening.MaxBrojClanova <= 0)
            return (false, "Maksimalan broj članova mora biti veći od 0.");

        _context.Treninzi.Add(trening);
        await _context.SaveChangesAsync();
        return (true, null);
    }

    public async Task <(bool Ok, string? Error)>UpdateAsync(Trening trening)
    {
        var existing = await _context.Treninzi
           .Include(t => t.Prijave)
           .FirstOrDefaultAsync(t => t.Id == trening.Id);

        if (existing is null)
            return (false, "Trening nije pronađen.");

        bool grupaExists = await _context.Grupe.AllAsync(g => g.Id == trening.GrupaId);
        if (!grupaExists)
            return (false, "Izabrana grupa ne postoji.");

        if (trening.MaxBrojClanova <= 0)
            return (false, "Maksimalan broj članova mora biti veći od 0.");

        if (trening.MaxBrojClanova < existing.Prijave.Count)
            return (false, $"Nije moguće smanjiti kapacitet ispod broja već prijavljenih članova ({existing.Prijave.Count}).");

        existing.GrupaId = trening.GrupaId;
        existing.DatumVremePocetka = trening.DatumVremePocetka;
        existing.Sala = string.IsNullOrWhiteSpace(trening.Sala) ? existing.Sala : trening.Sala.Trim();
        existing.MaxBrojClanova = trening.MaxBrojClanova;

        await _context.SaveChangesAsync();
        return (true, null);
    }

    public async Task <(bool Ok, string? Error)> DeleteAsync(int id)
    {
        var trening = await _context.Treninzi
            .Include(t => t.Prijave)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (trening is null)
            return (false, "Trening nije pronađen.");

        if (trening.Prijave.Any())
            return (false, "Nije moguće obrisati trening jer već ima prijavljenih člavona.");

        _context.Treninzi.Remove(trening);
        await _context.SaveChangesAsync();
        return (true, null);
    }
}