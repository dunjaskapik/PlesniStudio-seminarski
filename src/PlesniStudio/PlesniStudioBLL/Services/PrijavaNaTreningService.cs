using Microsoft.EntityFrameworkCore;
using PlesniStudioBLL.DTOs;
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

    public async Task<List<PrijavaNaTreningDto>> GetAllAsync()
    {
        return await _context.PrijaveNaTrening
            .Include(p => p.Clan)
            .Include(p => p.Trening)
                .ThenInclude(t => t.Grupa)
            .OrderByDescending(p => p.VremePrijave)
            .Select(p => MapToDto(p))
            .ToListAsync();
    }

    public async Task<List<PrijavaNaTreningDto>> GetByTrenerAsync(string trenerId)
    {
        return await _context.PrijaveNaTrening
            .Include(p => p.Clan)
            .Include(p => p.Trening)
                .ThenInclude(t => t.Grupa)
            .Where(p => p.Trening.Grupa.TrenerId == trenerId)
            .OrderByDescending(p => p.VremePrijave)
            .Select(p => MapToDto(p))
            .ToListAsync();
    }

    public async Task<List<PrijavaNaTreningDto>> GetByTreningAsync(int treningId)
    {
        return await _context.PrijaveNaTrening
            .Include(p => p.Clan)
            .Include(p => p.Trening)
                .ThenInclude(t => t.Grupa)
            .Where(p => p.TreningId == treningId)
            .OrderBy(p => p.VremePrijave)
            .Select(p => MapToDto(p))
            .ToListAsync();
    }

    public async Task<List<PrijavaNaTreningDto>> GetByClanAsync(string clanId)
    {
        return await _context.PrijaveNaTrening
            .Include(p => p.Clan)
            .Include(p => p.Trening)
                .ThenInclude(t => t.Grupa)
            .Where(p => p.ClanId == clanId)
            .OrderByDescending(p => p.VremePrijave)
            .Select(p => MapToDto(p))
            .ToListAsync();
    }

    public async Task<PrijavaNaTreningDto?> GetByIdAsync(int id)
    {
        return await _context.PrijaveNaTrening
            .Include(p => p.Clan)
            .Include(p => p.Trening)
                .ThenInclude(t => t.Grupa)
            .Where(p => p.Id == id)
            .Select(p => MapToDto(p))
            .FirstOrDefaultAsync();
    }

    public async Task<bool> MozeUpravljatiTrenerAsync(int prijavaId, string trenerId)
    {
        if (string.IsNullOrWhiteSpace(trenerId))
            return false;

        return await _context.PrijaveNaTrening
            .AnyAsync(p => p.Id == prijavaId && p.Trening.Grupa.TrenerId == trenerId);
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
        if (activeCount >= trening.MaxBrojClanova || (trening.Grupa is not null && activeCount >= trening.Grupa.MaxKapacitet))
            return (false, "Popunjen je maksimalan broj članova za trening/grupu.");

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

    public async Task<(bool Ok, string? Error, int Kreirano)> CreateZaGrupuMesecAsync(
        string clanId,
        int grupaId,
        int godina,
        int mesec)
    {
        bool clanExist = await _context.Users.AnyAsync(u => u.Id == clanId);
        if (!clanExist)
            return (false, "Član nije pronađen.", 0);

        var grupa = await _context.Grupe.FirstOrDefaultAsync(g => g.Id == grupaId);
        if (grupa is null)
            return (false, "Izabrana grupa ne postoji.", 0);

        var pocetakMeseca = new DateTime(godina, mesec, 1, 0, 0, 0);
        var krajMeseca = pocetakMeseca.AddMonths(1);

        var treninziUMesecu = await _context.Treninzi
            .Include(t => t.Prijave)
            .Where(t => t.GrupaId == grupaId &&
                        t.DatumVremePocetka >= pocetakMeseca &&
                        t.DatumVremePocetka < krajMeseca)
            .OrderBy(t => t.DatumVremePocetka)
            .ToListAsync();

        if (treninziUMesecu.Count == 0)
            return (false, "Za izabranu grupu i mesec nema zakazanih treninga.", 0);

        var novePrijave = new List<PrijavaNaTrening>();
        int vecPrijavljen = 0;
        int puno = 0;

        foreach (var trening in treninziUMesecu)
        {
            bool vecPostoji = trening.Prijave.Any(p => p.ClanId == clanId && p.Status != "Otkazano");
            if (vecPostoji)
            {
                vecPrijavljen++;
                continue;
            }

            int activeCount = trening.Prijave.Count(p => p.Status != "Otkazano");
            if (activeCount >= trening.MaxBrojClanova || activeCount >= grupa.MaxKapacitet)
            {
                puno++;
                continue;
            }

            novePrijave.Add(new PrijavaNaTrening
            {
                ClanId = clanId,
                TreningId = trening.Id,
                VremePrijave = DateTime.UtcNow,
                Status = "Prijavljen"
            });
        }

        if (novePrijave.Count == 0)
        {
            if (vecPrijavljen == treninziUMesecu.Count)
                return (false, "Već ste prijavljeni na sve termine ove grupe u izabranom mesecu.", 0);

            return (false, "Nema slobodnih mesta na terminima ove grupe u izabranom mesecu.", 0);
        }

        _context.PrijaveNaTrening.AddRange(novePrijave);
        await _context.SaveChangesAsync();

        string? napomena = null;
        if (vecPrijavljen > 0 || puno > 0)
        {
            napomena = $"Prijavljeni ste na {novePrijave.Count} od {treninziUMesecu.Count} termina (već prijavljeni: {vecPrijavljen}, popunjeno: {puno}).";
        }

        return (true, napomena, novePrijave.Count);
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

    public async Task<(bool Ok, string? Error)> DeleteAsync(int id)
    {
        var prijava = await _context.PrijaveNaTrening.FindAsync(id);
        if (prijava is null)
            return (false, "Prijava nije pronađena.");

        _context.PrijaveNaTrening.Remove(prijava);
        await _context.SaveChangesAsync();
        return (true, null);
    }

    private static PrijavaNaTreningDto MapToDto(PrijavaNaTrening p) => new()
    {
        Id = p.Id,
        ClanId = p.ClanId,
        ClanPrikaz = string.IsNullOrWhiteSpace(p.Clan.Ime) && string.IsNullOrWhiteSpace(p.Clan.Prezime)
            ? (p.Clan.Email ?? p.ClanId)
            : $"{p.Clan.Ime} {p.Clan.Prezime} ({p.Clan.Email})",
        TreningId = p.TreningId,
        GrupaNaziv = p.Trening.Grupa.Naziv,
        DatumVremePocetka = p.Trening.DatumVremePocetka,
        Sala = p.Trening.Sala,
        VremePrijave = p.VremePrijave,
        Status = p.Status
    };
}