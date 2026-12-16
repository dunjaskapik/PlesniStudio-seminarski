using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query.Internal;
using PlesniStudioBLL.DTOs;
using PlesniStudioDAL.Data;
using PlesniStudioDAL.Entities;


namespace PlesniStudioBLL.Services;

public class TreningService
{
    private readonly PlesniStudioDbContext _context;

    public TreningService(PlesniStudioDbContext context)
    {
        _context = context;
    }

    public async Task<List<TreningDto>> GetAllAsync()
    {
        return await _context.Treninzi
            .Include(t => t.Grupa)
                .ThenInclude(g => g.PlesniStil)
            .OrderByDescending(t => t.DatumVremePocetka)
            .Select(t => new TreningDto
            {
                Id = t.Id,
                GrupaId = t.GrupaId,
                GrupaNaziv = t.Grupa.Naziv,
                PlesniStilNaziv = t.Grupa.PlesniStil.Naziv,
                DatumVremePocetka = t.DatumVremePocetka,
                Sala = t.Sala,
                MaxBrojClanova = t.MaxBrojClanova,
                BrojPrijavljenih = t.Prijave.Count(p => p.Status != "Otkazano")
            })
            .ToListAsync();
    }

    public async Task<List<TreningDto>> GetGrupaAsync(int grupaId)
    {
        return await _context.Treninzi
            .Include(t => t.Grupa)
                .ThenInclude(g => g.PlesniStil)
            .Include(t => t.Prijave)
            .Where(t => t.GrupaId == grupaId)
            .OrderBy(t => t.DatumVremePocetka)
            .Select(t => new TreningDto
            {
                Id = t.Id,
                GrupaId = t.GrupaId,
                GrupaNaziv = t.Grupa.Naziv,
                PlesniStilNaziv = t.Grupa.PlesniStil.Naziv,
                DatumVremePocetka = t.DatumVremePocetka,
                Sala = t.Sala,
                MaxBrojClanova = t.MaxBrojClanova,
                BrojPrijavljenih = t.Prijave.Count(p => p.Status != "Otkazano")
            })
            .ToListAsync();
    }

    public async Task<TreningDto?> GetByIdAsync(int id)
    {
        return await _context.Treninzi
            .Include(t => t.Grupa)
                .ThenInclude(g => g.PlesniStil)
            .Include(t => t.Prijave)
                .ThenInclude(p => p.Clan)
            .Where(t => t.Id == id)
            .Select(t => new TreningDto
            {
                Id = t.Id,
                GrupaId = t.GrupaId,
                GrupaNaziv = t.Grupa.Naziv,
                PlesniStilNaziv = t.Grupa.PlesniStil.Naziv,
                DatumVremePocetka = t.DatumVremePocetka,
                Sala = t.Sala,
                MaxBrojClanova = t.MaxBrojClanova,
                BrojPrijavljenih = t.Prijave.Count(p => p.Status != "Otkazano"),
                Prijave = t.Prijave.Select(p => new PrijavaNaTreningDto
                {
                    Id = p.Id,
                    ClanId = p.ClanId,
                    ClanPrikaz = string.IsNullOrWhiteSpace(p.Clan.Ime) && string.IsNullOrWhiteSpace(p.Clan.Prezime)
                        ? (p.Clan.Email ?? p.ClanId)
                        : $"{p.Clan.Ime} {p.Clan.Prezime}",
                    TreningId = p.TreningId,
                    GrupaNaziv = t.Grupa.Naziv,
                    DatumVremePocetka = t.DatumVremePocetka,
                    Sala = t.Sala,
                    VremePrijave = p.VremePrijave,
                    Status = p.Status
                }).ToList()
            })
            .FirstOrDefaultAsync();
    }

    public async Task<(bool Ok, string? Error)> CreateAsync(TreningDto dto)
    {
        bool grupaExists = await _context.Grupe.AnyAsync(g => g.Id == dto.GrupaId);
        if (!grupaExists)
            return (false, "Izabrana grupa ne postoji.");

        if (dto.MaxBrojClanova <= 0)
            return (false, "Maksimalan broj članova mora biti veći od 0.");

        var ociscenaSala = string.IsNullOrWhiteSpace(dto.Sala) ? "Sala 1" : dto.Sala.Trim();

        bool salaZauzeta = await _context.Treninzi.AnyAsync(t =>
        t.Sala == ociscenaSala &&
        t.DatumVremePocetka > dto.DatumVremePocetka.AddMinutes(-60) &&
        t.DatumVremePocetka < dto.DatumVremePocetka.AddMinutes(60));

        if (salaZauzeta)
            return (false, $"Sala '{ociscenaSala}' je već zauzeta u izabranom terminu.");

        var trening = new Trening
        {
            GrupaId = dto.GrupaId,
            DatumVremePocetka = dto.DatumVremePocetka,
            Sala = ociscenaSala,
            MaxBrojClanova = dto.MaxBrojClanova
        };

        _context.Treninzi.Add(trening);
        await _context.SaveChangesAsync();
        return (true, null);
    }

    public async Task<(bool Ok, string? Error, int Kreirano)> GenerisiRasporedAsync(
        int grupaId,
        DateTime datumOd,
        DateTime datumDo,
        TimeSpan vremePocetka,
        List<DayOfWeek> daniUNedelji,
        string sala,
        int maxBrojClanova)
    {
        bool grupaExists = await _context.Grupe.AnyAsync(g => g.Id == grupaId);
        if (!grupaExists)
            return (false, "Izabrana grupa ne postoji.", 0);

        if (daniUNedelji == null || daniUNedelji.Count == 0)
            return (false, "Izaberi bar jedan dan u nedelji.", 0);

        if (datumDo.Date < datumOd.Date)
            return (false, "Krajnji datum ne može biti pre početnog datuma.", 0);

        if (maxBrojClanova <= 0)
            return (false, "Maksimalan broj članova mora biti veći od 0.", 0);

        var ociscenaSala = string.IsNullOrWhiteSpace(sala) ? "Sala 1" : sala.Trim();
        var zauzetiTerminiUSali = await _context.Treninzi
            .Where(t => t.Sala == ociscenaSala &&
                        t.DatumVremePocetka >= datumOd.Date.AddDays(-1) &&
                         t.DatumVremePocetka <= datumDo.Date.AddDays(2))
            .Select(t => new { t.GrupaId, t.DatumVremePocetka })
            .ToListAsync();

        var noviTreninzi = new List<Trening>();
        int preskocenoZbogSale = 0;

        for (var dan = datumOd.Date; dan <= datumDo.Date; dan = dan.AddDays(1))
        {
            if (daniUNedelji.Contains(dan.DayOfWeek))
            {
                var termin = dan.Add(vremePocetka);

                bool istaGrupaVecImaTermin = zauzetiTerminiUSali
                    .Any(t => t.GrupaId == grupaId &&
                               t.DatumVremePocetka == termin);

                bool salaZauzeta = zauzetiTerminiUSali
                    .Any(t => t.GrupaId != grupaId &&
                        Math.Abs((t.DatumVremePocetka - termin).TotalMinutes) < 60);

                if (!istaGrupaVecImaTermin && !salaZauzeta)
                {
                    noviTreninzi.Add(new Trening
                    {
                        GrupaId = grupaId,
                        DatumVremePocetka = termin,
                        Sala = ociscenaSala,
                        MaxBrojClanova = maxBrojClanova
                    });
                }
                else if (salaZauzeta)
                {
                    preskocenoZbogSale++;
                }
            }
        }

        if (noviTreninzi.Count == 0)
        {
            if (preskocenoZbogSale > 0)
                return(false, $"Nije generisan nijedan trening — sala '{ociscenaSala}' je već zauzeta u svim izabranim terminima ({preskocenoZbogSale}).", 0);
           
            return (false, "U izabranom periodu nema novih termina za zadate dane (ili svi već postoje).", 0);
        }
        _context.Treninzi.AddRange(noviTreninzi);
        await _context.SaveChangesAsync();

        if (preskocenoZbogSale > 0)
            return(true, $"Generisano {noviTreninzi.Count} treninga (preskočeno {preskocenoZbogSale} jer je sala '{ociscenaSala}' već bila zauzeta).", noviTreninzi.Count);

        return (true, null, noviTreninzi.Count);
    }
    public async Task<(bool Ok, string? Error)> UpdateAsync(TreningDto dto)
    {
        var existing = await _context.Treninzi
           .Include(t => t.Prijave)
           .FirstOrDefaultAsync(t => t.Id == dto.Id);

        if (existing is null)
            return (false, "Trening nije pronađen.");

        bool grupaExists = await _context.Grupe.AnyAsync(g => g.Id == dto.GrupaId);
        if (!grupaExists)
            return (false, "Izabrana grupa ne postoji.");

        if (dto.MaxBrojClanova <= 0)
            return (false, "Maksimalan broj članova mora biti veći od 0.");

        if (dto.MaxBrojClanova < existing.Prijave.Count)
            return (false, $"Nije moguće smanjiti kapacitet ispod broja već prijavljenih članova ({existing.Prijave.Count}).");

        var ociscenaSala = string.IsNullOrWhiteSpace(dto.Sala) ? existing.Sala : dto.Sala.Trim();

        bool promenjenTerminIliSala =
            existing.DatumVremePocetka != dto.DatumVremePocetka ||
            !string.Equals(existing.Sala, ociscenaSala, StringComparison.OrdinalIgnoreCase);

        if (promenjenTerminIliSala)
        {
            bool salaZauzeta = await _context.Treninzi.AnyAsync(t =>
                t.Id != dto.Id &&
                t.Sala == ociscenaSala &&
                t.DatumVremePocetka > dto.DatumVremePocetka.AddMinutes(-60) &&
                t.DatumVremePocetka < dto.DatumVremePocetka.AddMinutes(60));

            if (salaZauzeta)
                return (false, $"Sala '{ociscenaSala}' je već zauzeta u izabranom terminu.");
        }

        existing.GrupaId = dto.GrupaId;
        existing.DatumVremePocetka = dto.DatumVremePocetka;
        existing.Sala = ociscenaSala;
        existing.MaxBrojClanova = dto.MaxBrojClanova;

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