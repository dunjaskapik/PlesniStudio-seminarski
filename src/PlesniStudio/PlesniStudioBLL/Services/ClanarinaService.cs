using Microsoft.EntityFrameworkCore;
using PlesniStudioBLL.DTOs;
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

    public async Task<List<ClanarinaDto>> GetAllAsync()
    {
        return await _context.Clanarine
            .Include(c => c.Clan)
            .Include(c => c.Grupa)
                .ThenInclude(g => g.PlesniStil)
            .OrderByDescending(c => c.DatumOd)
            .Select(c => MapToDto(c))
            .ToListAsync();
    }

    public async Task<List<ClanarinaDto>> GetByTrenerAsync(string trenerId)
    {
        var prijavljeniClanoviIds = await _context.PrijaveNaTrening
            .Where(p => p.Trening.Grupa.TrenerId == trenerId)
            .Select(p => p.ClanId)
            .Distinct()
            .ToListAsync();

        return await _context.Clanarine
            .Include(c => c.Clan)
            .Include(c => c.Grupa)
                .ThenInclude(g => g.PlesniStil)
            .Where(c => c.Grupa.TrenerId == trenerId && prijavljeniClanoviIds.Contains(c.ClanId))
            .OrderByDescending(c => c.DatumOd)
            .Select(c => MapToDto(c))
            .ToListAsync();
    }

    public async Task<List<ClanarinaDto>> GetByClanAsync(string clanId)
    {
        return await _context.Clanarine
            .Include(c => c.Clan)
            .Include(c => c.Grupa)
                .ThenInclude(g => g.PlesniStil)
            .Where(c => c.ClanId == clanId)
            .OrderByDescending(c => c.DatumOd)
            .Select(c => MapToDto(c))
            .ToListAsync();
    }

    public async Task<ClanarinaDto?> GetByIdAsync(int id)
    {
        return await _context.Clanarine
            .Include(c => c.Clan)
            .Include(c => c.Grupa)
                .ThenInclude(g => g.PlesniStil)
            .Where(c => c.Id == id)
            .Select(c => MapToDto(c))
            .FirstOrDefaultAsync();
    }

    public async Task<bool> MozeUpravljatiTrenerAsync(string clanId, int grupaId, string trenerId)
    {
        if (string.IsNullOrWhiteSpace(clanId) || string.IsNullOrWhiteSpace(trenerId))
            return false;

        bool jeGrupaTrenera = await _context.Grupe
            .AnyAsync(g => g.Id == grupaId && g.TrenerId == trenerId);

        if (!jeGrupaTrenera)
            return false;

        return await _context.PrijaveNaTrening
            .AnyAsync(p => p.ClanId == clanId && p.Trening.GrupaId == grupaId);
    }

    public async Task<List<KorisnikDto>> GetClanoviPrijavljeniKodTreneraAsync(string trenerId, List<KorisnikDto> sviClanovi)
    {
        var prijavljeniIds = await _context.PrijaveNaTrening
            .Where(p => p.Trening.Grupa.TrenerId == trenerId)
            .Select(p => p.ClanId)
            .Distinct()
            .ToListAsync();

        var setIds = prijavljeniIds.ToHashSet();
        return sviClanovi.Where(c => setIds.Contains(c.Id)).ToList();
    }

    public async Task<(bool Ok, string? Error)> CreateAsync(ClanarinaDto dto)
    {
        bool clanExists = await _context.Users.AnyAsync(u => u.Id == dto.ClanId);
        if (!clanExists)
            return (false, "Izabrani član ne postoji.");

        var grupa = await _context.Grupe.FindAsync(dto.GrupaId);
        if (grupa is null)
            return (false, "Izabrana grupa ne postoji.");

        if (dto.DatumDo < dto.DatumOd)
            return (false, "Datum završetka ne može biti pre datuma početka.");

        if (dto.Iznos < 0 || dto.Iznos > 1000000)
            return (false, "Iznos članarine mora biti između 0 i 1.000.000.");

        var clanarina = new Clanarina
        {
            ClanId = dto.ClanId,
            GrupaId = dto.GrupaId,
            DatumOd = dto.DatumOd,
            DatumDo = dto.DatumDo,
            Iznos = dto.Iznos,
            Placeno = dto.Placeno,
            DatumUplate = dto.Placeno ? (dto.DatumUplate ?? DateTime.UtcNow) : null
        };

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

    private static ClanarinaDto MapToDto(Clanarina c) => new()
    {
        Id = c.Id,
        ClanId = c.ClanId,
        ClanPrikaz = string.IsNullOrWhiteSpace(c.Clan.Ime) && string.IsNullOrWhiteSpace(c.Clan.Prezime)
            ? (c.Clan.Email ?? c.ClanId)
            : $"{c.Clan.Ime} {c.Clan.Prezime} ({c.Clan.Email})",
        GrupaId = c.GrupaId,
        GrupaNaziv = c.Grupa.Naziv,
        PlesniStilNaziv = c.Grupa.PlesniStil.Naziv,
        DatumOd = c.DatumOd,
        DatumDo = c.DatumDo,
        Iznos = c.Iznos,
        Placeno = c.Placeno,
        DatumUplate = c.DatumUplate
    };
}