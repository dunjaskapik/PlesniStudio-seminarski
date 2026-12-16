using Microsoft.EntityFrameworkCore;
using PlesniStudioBLL.DTOs;
using PlesniStudioDAL.Data;

namespace PlesniStudioBLL.Services;

public class KorisnikService
{

    private readonly PlesniStudioDbContext _context;
    public KorisnikService(PlesniStudioDbContext context)
    {
        _context = context;
    }

    public async Task<List<KorisnikDto>> GetAllAsync()
    {
        var korisnici = await _context.Users
            .OrderBy(u => u.Prezime)
            .ThenBy(u => u.Ime)
            .Select(u => new
            {
                u.Id,
                Ime = u.Ime ?? string.Empty,
                Prezime = u.Prezime ?? string.Empty,
                Email = u.Email ?? string.Empty,
                UserName = u.UserName ?? string.Empty
            })
            .ToListAsync();

        return korisnici.Select(u =>
        {
            var punoIme = $"{u.Ime} {u.Prezime}".Trim();
            var oznaka = string.IsNullOrWhiteSpace(punoIme) ? u.UserName : punoIme;
            var prikaz = string.IsNullOrWhiteSpace(u.Email) ? oznaka : $"{oznaka} ({u.Email})";

            return new KorisnikDto
            {
                Id = u.Id,
                Prikaz = prikaz
            };
        }).ToList();
    }

    public async Task<List<KorisnikDto>> GetTreneriAsync()
    {
        var korisnici = await _context.Users
            .Where(u => u.Email != null && u.Email.ToLower().Contains("trener"))
            .OrderBy(u => u.Prezime)
            .ThenBy(u => u.Ime)
            .Select(u => new
            {
                u.Id,
                Ime = u.Ime ?? string.Empty,
                Prezime = u.Prezime ?? string.Empty,
                Email = u.Email ?? string.Empty,
                UserName = u.UserName ?? string.Empty
            })
            .ToListAsync();

        return korisnici.Select(u =>
        {
            var punoIme = $"{u.Ime} {u.Prezime}".Trim();
            var oznaka = string.IsNullOrWhiteSpace(punoIme) ? u.UserName : punoIme;
            var prikaz = string.IsNullOrWhiteSpace(u.Email) ? oznaka : $"{oznaka} ({u.Email})";

            return new KorisnikDto
            {
                Id = u.Id,
                Prikaz = prikaz
            };
        }).ToList();
    }

    public async Task<List<KorisnikDto>> GetClanoviAsync()
    {
        var korisnici = await _context.Users
            .Where(u => u.Email != null && u.Email.ToLower().Contains("clan"))
            .OrderBy(u => u.Prezime)
            .ThenBy(u => u.Ime)
            .Select(u => new
            {
                u.Id,
                Ime = u.Ime ?? string.Empty,
                Prezime = u.Prezime ?? string.Empty,
                Email = u.Email ?? string.Empty,
                UserName = u.UserName ?? string.Empty,
            })
            .ToListAsync();

        return korisnici.Select(u =>
        {
            var punoIme = $"{u.Ime} {u.Prezime}".Trim();
            var oznaka = string.IsNullOrWhiteSpace(punoIme) ? u.UserName : punoIme;
            var prikaz = string.IsNullOrWhiteSpace(u.Email) ? oznaka : $"{oznaka} ({u.Email})";

            return new KorisnikDto
            {
                Id = u.Id,
                Prikaz = prikaz,
            };
        }).ToList();
    }
}