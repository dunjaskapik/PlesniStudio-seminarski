using Microsoft.EntityFrameworkCore;
using PlesniStudioBLL.DTOs;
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

    public async Task<List<GrupaDto>> GetAllAsync()
    {
        return await _context.Grupe
            .Include(g => g.PlesniStil)
            .Include(g => g.Trener)
            .OrderBy(g => g.PlesniStil.Naziv)
            .ThenBy(g => g.Naziv)
            .Select(g => new GrupaDto
            {
                Id = g.Id,
                Naziv = g.Naziv,
                PlesniStilId = g.PlesniStilId,
                PlesniStilNaziv = g.PlesniStil.Naziv,
                TrenerId = g.TrenerId,
                TrenerPrikaz = g.Trener == null
                    ? "-"
                    : (string.IsNullOrWhiteSpace(g.Trener.Ime) && string.IsNullOrWhiteSpace(g.Trener.Prezime)
                        ? (g.Trener.Email ?? "-")
                        : $"{g.Trener.Ime ?? ""} {g.Trener.Prezime ?? ""}".Trim()),
                MesecnaCena = g.MesecnaCena,
                MaxKapacitet = g.MaxKapacitet,
                Opis = g.Opis,
                Aktivna = g.Aktivna
            })
            .ToListAsync();
    }

    public async Task<GrupaDto?> GetByIdAsync(int id)
    {
        return await _context.Grupe
            .Include(g => g.PlesniStil)
            .Include(g => g.Trener)
            .Where(g => g.Id == id)
            .Select(g => new GrupaDto
            {
                Id = g.Id,
                Naziv = g.Naziv,
                PlesniStilId = g.PlesniStilId,
                PlesniStilNaziv = g.PlesniStil.Naziv,
                TrenerId = g.TrenerId,
                TrenerPrikaz = g.Trener == null
                    ? "-"
                    : (string.IsNullOrWhiteSpace(g.Trener.Ime) && string.IsNullOrWhiteSpace(g.Trener.Prezime)
                        ? (g.Trener.Email ?? "-")
                        : $"{g.Trener.Ime ?? ""} {g.Trener.Prezime ?? ""}".Trim()),
                MesecnaCena = g.MesecnaCena,
                MaxKapacitet = g.MaxKapacitet,
                Opis = g.Opis,
                Aktivna = g.Aktivna
            })
            .FirstOrDefaultAsync();
    }

    public async Task<(bool Ok, string? Error)> CreateAsync(GrupaDto dto)
    {
        var naziv = (dto.Naziv ?? string.Empty).Trim();

        if (string.IsNullOrWhiteSpace(naziv))
            return (false, "Naziv grupe je obavezan.");

        if (dto.MesecnaCena <= 0)
            return (false, "Mesečna cena mora biti veća od 0.");

        if (dto.MaxKapacitet <= 0)
            return (false, "Maksimalan kapacitet mora biti veći od 0.");

        bool stilExist = await _context.PlesniStilovi.AnyAsync(s => s.Id == dto.PlesniStilId);
        if (!stilExist)
            return (false, "Izabrani plesni stil ne postoji.");

        bool duplicate = await _context.Grupe.AnyAsync(g => g.PlesniStilId == dto.PlesniStilId && g.Naziv.ToLower() == naziv.ToLower());
        if (duplicate)
            return (false, "Grupa sa tim nazivom već postoji u okviru izabranog plesnog stila.");

        var grupa = new Grupa
        {
            Naziv = naziv,
            PlesniStilId = dto.PlesniStilId,
            TrenerId = string.IsNullOrWhiteSpace(dto.TrenerId) ? null : dto.TrenerId,
            MesecnaCena = dto.MesecnaCena,
            MaxKapacitet = dto.MaxKapacitet,
            Opis = string.IsNullOrWhiteSpace(dto.Opis) ? null : dto.Opis.Trim(),
            Aktivna = dto.Aktivna
        };

        _context.Grupe.Add(grupa);
        await _context.SaveChangesAsync();
        return (true, null);
    }

    public async Task<(bool Ok, string? Error)> UpdateAsync(GrupaDto dto)
    {
        var existing = await _context.Grupe.FindAsync(dto.Id);
        if (existing is null)
            return (false, "Grupa nije pronađena.");

        var naziv = (dto.Naziv ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(naziv))
            return (false, "Naziv grupe je obavezan.");

        if (dto.MesecnaCena <= 0)
            return (false, "Mesečna cena mora biti veća od 0.");

        if (dto.MaxKapacitet <= 0)
            return (false, "Maksimalan kapacitet mora biti veći od 0.");

        bool stilExists = await _context.PlesniStilovi.AnyAsync(s => s.Id == dto.PlesniStilId);
        if (!stilExists)
            return (false, "Izabrani plesni stil ne postoji.");

        bool duplicate = await _context.Grupe.AnyAsync(g => g.Id != dto.Id && g.PlesniStilId == dto.PlesniStilId && g.Naziv.ToLower() == naziv.ToLower());
        if (duplicate)
            return (false, "Druga grupa u ovom plesnom stilu već koristi taj naziv.");

        existing.Naziv = naziv;
        existing.PlesniStilId = dto.PlesniStilId;
        existing.TrenerId = string.IsNullOrWhiteSpace(dto.TrenerId) ? null : dto.TrenerId;
        existing.MesecnaCena = dto.MesecnaCena;
        existing.MaxKapacitet = dto.MaxKapacitet;
        existing.Opis = string.IsNullOrWhiteSpace(dto.Opis) ? null : dto.Opis.Trim();
        existing.Aktivna = dto.Aktivna;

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