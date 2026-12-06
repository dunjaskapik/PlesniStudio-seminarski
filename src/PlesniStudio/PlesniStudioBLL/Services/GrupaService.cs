using Microsoft.EntityFrameworkCore;
using PlesniStudioDAL.Data;
using PlesniStudioDAL.Entities;

namespace PlesniStudioBLL.Services;

public class GrupaService
{ 
    private readonly PlesniStudioDbContext _context;

    public GrupaService(PlesniStudioDbContext context)
    {
        _context = context;
    }

    public async Task<List<Grupa>>GetAllAsync()
    {
        return await _context.Grupe
            .Include(g => g.PlesniStil)
            .Include(g => g.Trener)
            .OrderBy(g => g.PlesniStil.Naziv)
            .ThenBy(g => g.Naziv)
            .ToListAsync();
    }

    public async Task<Grupa?>GetByIdAsync(int id)
    {
        return await _context.Grupe
            .Include(g => g.PlesniStil)
            .Include(g => g.Trener)
            .FirstOrDefaultAsync(g => g.Id == id);
    }

    public async Task<(bool Ok, string? Error)>CreateAsync(Grupa grupa)
    {
        grupa.Naziv = grupa.Naziv.Trim();

        if (string.IsNullOrWhiteSpace(grupa.Naziv))
            return (false, "Naziv grupe je obavezan.");

        if (grupa.MesecnaCena <= 0)
            return (false, "Mesečna cena mora biti veća od 0.");

        bool stilExist = await _context.PlesniStilovi.AnyAsync(s => s.Id == grupa.PlesniStilId);
        if (!stilExist)
            return (false, "Izabrani plesni stil ne postoji.");

        bool duplicate = await _context.Grupe.AnyAsync(g => g.PlesniStilId == grupa.PlesniStilId && g.Naziv.ToLower() == grupa.Naziv.ToLower());

        if (duplicate)
            return (false, "Grupa sa tim nazivom već postoji u okviru izabranog plesnog stila");

        _context.Grupe.Add(grupa);
        await _context.SaveChangesAsync();
        return (true, null);
    }

    public async Task<(bool Ok, string? Error)> UpdateAsync(Grupa grupa) 
    {
        var existing = await _context.Grupe.FindAsync(grupa.Id);
        if (existing is null)
            return (false, "Grupa nije pronađena.");

        grupa.Naziv = grupa.Naziv.Trim();
        if (string.IsNullOrWhiteSpace(grupa.Naziv))
            return (false, "Naziv grupe je obavezan");

        if (grupa.MesecnaCena <= 0)
            return (false, "Mesečna cena mora biti veća od 0.");

        bool stilExists = await _context.PlesniStilovi.AnyAsync(s => s.Id == grupa.PlesniStilId);
        if (!stilExists)
            return (false, "Izabrani plesni stil ne postoji.");

        bool duplicate = await _context.Grupe.AnyAsync(g => g.Id != grupa.Id && g.PlesniStilId == grupa.PlesniStilId && g.Naziv.ToLower() == grupa.Naziv.ToLower());

        if (duplicate)
            return (false, "Druga grupa u ovom plesnom stilu već koristi taj naziv.");

        existing.Naziv = grupa.Naziv;
        existing.PlesniStilId = grupa.PlesniStilId;
        existing.TrenerId = grupa.TrenerId;
        existing.MesecnaCena = grupa.MesecnaCena;

        await _context.SaveChangesAsync();
        return (true, null);
    }

    public async Task<(bool Ok, string? Error)> DeleteAsync(int id)
    {
        var grupa = await _context.Grupe
            .Include(g => g.Treninzi)
            .Include(g => g.Clanarine)
            .FirstOrDefaultAsync(g => g.Id == id);

        if (grupa is null)
            return (false, "Grupa nije pronađena.");

        if (grupa.Treninzi.Any() || grupa.Clanarine.Any())
            return (false, "Nije moguće obrisati grupu jer ima zakazane treninge ili evidentirane članarine.");

        _context.Grupe.Remove(grupa);
        await _context.SaveChangesAsync();
        return (true, null);
    }

}