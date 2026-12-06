using Microsoft.EntityFrameworkCore;
using PlesniStudioDAL.Data;
using PlesniStudioDAL.Entities;

namespace PlesniStudioBLL.Services;

public class PrijavaNaTreningService
{
    private readonly PlesniStudioDbContext _context;

    public PrijavaNaTreningService(PlesniStudioDbContext context)
    {
        _context = context;
    }

    public async Task<List<PrijavaNaTrening>>GetAllAsync()
    {
        return await _context.PrijaveNaTrening
            .Include(p => p.Clan)
            .Include(p => p.Trening)
            .ThenInclude(t => t.Grupa)
            .OrderByDescending(p => p.VremePrijave)
            .ToListAsync();
    }

    public async Task<List<PrijavaNaTrening>>GetByTreningAsync(int treningId)
    {
        return await _context.PrijaveNaTrening
            .Include(p => p.Clan)
            .Where(p => p.TreningId == treningId)
            .OrderBy(p => p.VremePrijave)
            .ToListAsync();
    }

    public async Task<List<PrijavaNaTrening>> GetByClanAsync(string clanId)
    {
        return await _context.PrijaveNaTrening
        .Include(p => p.Trening)
            .ThenInclude(t => t.Grupa)
        .Where(p => p.ClanId == clanId)
        .OrderByDescending(p => p.VremePrijave)
        .ToListAsync();
    }
     public async Task<PrijavaNaTrening?> GetByIdAsync(int id)
    {
        return await _context.PrijaveNaTrening
        .Include(p => p.Clan)
        .Include(p => p.Trening)
            .ThenInclude(t => t.Grupa)
         .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<(bool Ok, string? Error)> CreateAsync(string clanId, int treningId)
    {
        var trening = await _context.Treninzi
            .Include(t => t.Grupa)
            .Include(t => t.Prijave)
            .FirstOrDefaultAsync(t => t.Id == treningId);

        if (trening is null)
            return (false, "Trening nije pronađen.");

        bool clanExist = await _context.Users.AnyAsync(u => u.Id == clanId);
        if (!clanExist)
            return (false, "Član nije pronađen.");

        bool alreadyExists = await _context.PrijaveNaTrening
            .AnyAsync(p => p.ClanId == clanId && p.TreningId == treningId && p.Status != "Otkazano");

        if (alreadyExists)
            return (false, "Član je već prijavljen na ovaj trening.");

        int activeCount = trening.Prijave.Count(p => p.Status != "Otkazano");
        if (trening.Grupa is not null && activeCount >= trening.Grupa.MaxKapacitet)
            return (false, "Popunjen je maksimalan broj članova za grupu.");

        var prijava = new PrijavaNaTrening
        {
            ClanId = clanId,
            TreningId = treningId,
            VremePrijave = DateTime.UtcNow,
            Status = "Prijavljen"
        };

        _context.PrijaveNaTrening.Add(prijava);
        await _context.SaveChangesAsync();
        return (true, null);
    }

    public async Task<(bool Ok, string? Error)> UpdateStatusAsync(int id, string status)
    {
        var prijava = await _context.PrijaveNaTrening.FindAsync(id);
        if (prijava is null)
            return (false, "Prijava nije pronađena.");

        if (string.IsNullOrWhiteSpace(status))
            return (false, "Status prijave je obavezan.");

        prijava.Status = status.Trim();
        await _context.SaveChangesAsync();
        return (true, null);
    }

    public async Task<(bool Ok, string?Error)>DeleteAsync(int id)
    {
        var prijava = await _context.PrijaveNaTrening.FindAsync(id);
        if (prijava is null)
            return (false, "Prijava nije pronađena.");

        _context.PrijaveNaTrening.Remove(prijava);
        await _context.SaveChangesAsync();
        return (true, null);
    }
}
