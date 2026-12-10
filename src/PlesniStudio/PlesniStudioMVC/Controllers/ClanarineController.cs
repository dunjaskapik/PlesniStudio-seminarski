using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PlesniStudioBLL.Services;
using PlesniStudioDAL.Data;
using PlesniStudioDAL.Entities;
using System.ComponentModel;
using System.Data;

namespace PlesniStudioMVC.Controllers;

public class ClanarineController : Controller
{
    private readonly ClanarinaService _clanarinaService;
    private readonly GrupaService _grupaService;
    private readonly PlesniStudioDbContext _context;

    public ClanarineController( ClanarinaService clanarinaService, GrupaService grupaService, PlesniStudioDbContext context)
    {
        _clanarinaService = clanarinaService;
        _grupaService = grupaService;
        _context = context;
    }

    public async Task<IActionResult>Index(int? grupaId, string? status)
    {
        var clanarine = await _clanarinaService.GetAllAsync();

        if (grupaId.HasValue && grupaId.Value > 0)
        {
            clanarine = clanarine.Where(c => c.GrupaId == grupaId.Value).ToList();
        }

        if (status =="placeno")
        {
            clanarine = clanarine.Where(c => c.Placeno).ToList();
        }
        else if (status =="neplaceno")
        {
            clanarine = clanarine.Where(c => !c.Placeno).ToList();
        }

        var grupe = await _grupaService.GetAllAsync();
        var stavkeGrupa = grupe.Select(g=>new
        {
            g.Id,
            Prikaz = g.PlesniStil is not null
            ? $"{g.Naziv} ({g.PlesniStil.Naziv})"
                : g.Naziv
        });

        ViewBag.FilterGrupe = new SelectList(stavkeGrupa, "Id", "Prikaz", grupaId);
        ViewBag.IzabraniStatus = status;

        return View(clanarine);
    }

    [HttpGet]
      public async Task<IActionResult> Create()
    {
        await PopuniListeAsync();
        var danas = DateTime.Today;
        return View(new Clanarina
        {
            DatumOd = danas,
            DatumDo = danas.AddMonths(1),
            Placeno = false
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult>Create(Clanarina clanarina)
    {
        if (!ModelState.IsValid)
        {
            await PopuniListeAsync(clanarina.ClanId, clanarina.GrupaId);
            return View(clanarina);
        }

        var (ok, error) = await _clanarinaService.CreateAsync(clanarina);
        if(!ok)
        {
            ModelState.AddModelError(string.Empty, error ?? "Greška pri čuvanju članarine.");
            await PopuniListeAsync(clanarina.ClanId, clanarina.GrupaId);
            return View(clanarina);
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task <IActionResult> Delete(int id)
    {
        var (ok, error) = await _clanarinaService.DeleteAsync(id);
        if(!ok)
            TempData["Error"] = error;

        return RedirectToAction(nameof(Index));
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> OznaciPlaceno(int id)
    {
        await _clanarinaService.OznaciKaoPlacenoAsync(id);
        return RedirectToAction(nameof(Index));
    }

    private async Task PopuniListeAsync (string? izabraniClanId = null, int? izabranaGrupaId=null)
    {
        var clanoviRaw = await _context.Users
            .OrderBy(u => u.Prezime)
            .ThenBy(u => u.Ime)
            .Select(u => new
            {
                u.Id,
                Ime = u.Ime ?? "",
                Prezime = u.Prezime ?? "",
                UserName = u.UserName ?? ""
            })
            .ToListAsync();

        var clanovi = clanoviRaw.Select(u=> new {
            u.Id,
            PunoIme = string.IsNullOrWhiteSpace($"{u.Ime} {u.Prezime}".Trim())
                ? u.UserName
                : $"{u.Ime} {u.Prezime}".Trim()
        });

        ViewBag.Clanovi = new SelectList(clanovi, "Id", "PunoIme", izabraniClanId);

        var grupe = await _grupaService.GetAllAsync();
        var stavkeGrupa = grupe.Select(g=> new
        {
            g.Id,
            Prikaz = g.PlesniStil is not null
                ? $"{g.Naziv} ({g.PlesniStil.Naziv}) - {g.MesecnaCena}"
                : $"{g.Naziv} - {g.MesecnaCena}"
        });

        ViewBag.Grupe = new SelectList(stavkeGrupa, "Id", "Prikaz", izabranaGrupaId);
    }
}