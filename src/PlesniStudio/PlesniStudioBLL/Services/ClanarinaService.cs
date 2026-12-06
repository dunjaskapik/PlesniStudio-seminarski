using Microsoft.EntityFrameworkCore;
using PlesniStudioDAL.Data;
using PlesniStudioDAL.Entities;

namespace PlesniStudioBLL.Services;

public class ClanarinaService
{
    private readonly PlesniStudioDbContext _context;

    public ClanarinaService(PlesniStudioDbContext context)
    {
        _context = context;
    }

    public async Task<List<Clanarina>>GetAllAsync()
    {
        return await _context.Clanarine
            .Include(c => c.Clan)
            .Include(c => c.Grupa)
            .ThenInclude(g => g.PlesniStil)
            .OrderByDescending(c => c.DatumOd)
            .ToListAsync();
    }

    public async Task<List<Clanarina>> GetByClanAsync(string clanId)
    {
        return await _context.Clanarine
            .Include(c => c.Grupa)
            .Where(c => c.ClanId == clanId)
            .OrderByDescending(c => c.DatumOd)
            .ToListAsync();
    }

    public async Task<Clanarina?> GetByIdAsync(int id)
    {
        return await _context.Clanarine
        .Include(c => c.Clan)
        .Include(c => c.Grupa)
        .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<(bool Ok, string? Error)> CreateAsync(Clanarina clanarina)
    {
        bool clanExists = await _context.Users.AnyAsync(u => u.Id == clanarina.ClanId);
        if (!clanExists)
            return (false, "Izabrani član ne postoji.");

        var grupa = await _context.Grupe.FindAsync(clanarina.GrupaId);
        if (grupa is null)
            return (false, "Izabrana grupa ne postoji.");

        if (clanarina.DatumDo < clanarina.DatumOd)
            return (false, "Datum završetka ne može biti pre datuma početka.");

        if (clanarina.Iznos <0 || clanarina.Iznos > 1000000)
            return (false, "Iznos članarine mora biti između 0 i 1.000.000.");

        if (clanarina.Placeno && clanarina.DatumUplate is null)
            clanarina.DatumUplate = DateTime.UtcNow;

        if (!clanarina.Placeno)
            clanarina.DatumUplate = null;

        _context.Clanarine.Add(clanarina);
        await _context.SaveChangesAsync();
        return (true, null);
    }
    public async Task<(bool Ok, string? Error)> OznaciKaoPlacenoAsync(int id, DateTime? datumUplate = null)
    {
        var clanarina = await _context.Clanarine.FindAsync(id);
        if (clanarina is null)
            return (false, "Članarina nije pronađena.");

        clanarina.Placeno = true;
        clanarina.DatumUplate = datumUplate ?? DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return (true, null);
    }
    public async Task<(bool Ok, string? Error)> DeleteAsync(int id)
    {
        var clanarina = await _context.Clanarine.FindAsync(id);
        if (clanarina is null)
            return (false, "Članarina nije pronađena.");

        _context.Clanarine.Remove(clanarina);
        await _context.SaveChangesAsync();
        return (true, null);
    }
}