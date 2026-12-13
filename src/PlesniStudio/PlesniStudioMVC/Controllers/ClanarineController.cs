using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PlesniStudioBLL.DTOs;
using PlesniStudioBLL.Services;
using PlesniStudioMVC.Models;

namespace PlesniStudioMVC.Controllers;

public class ClanarineController : Controller
{
    private readonly ClanarinaService _clanarinaService;
    private readonly GrupaService _grupaService;
    private readonly KorisnikService _korisnikService;

    public ClanarineController(
    {
        _clanarinaService = clanarinaService;
        _grupaService = grupaService;
        _korisnikService = korisnikService;
    }

    public async Task<IActionResult> Index(int? grupaId, string? status)
    {
        var clanarine = await _clanarinaService.GetAllAsync();

        if (grupaId.HasValue && grupaId.Value > 0)
        {
            clanarine = clanarine.Where(c => c.GrupaId == grupaId.Value).ToList();
        }

        if (status == "placeno")
        {
            clanarine = clanarine.Where(c => c.Placeno).ToList();
        }
        else if (status == "neplaceno")
        {
            clanarine = clanarine.Where(c => !c.Placeno).ToList();
        }

        var grupe = await _grupaService.GetAllAsync();
        var stavkeGrupa = grupe.Select(g => new
        {
            g.Id,
            Prikaz = !string.IsNullOrWhiteSpace(g.PlesniStilNaziv)
                ? $"{g.Naziv} ({g.PlesniStilNaziv})"
                : g.Naziv
        });

        ViewBag.FilterGrupe = new SelectList(stavkeGrupa, "Id", "Prikaz", grupaId);
        ViewBag.IzabraniStatus = status;

        return View(clanarine.Select(MapToVm).ToList());
    }

    [HttpGet]
      public async Task<IActionResult> Create()
    {
        await PopuniListeAsync();
        var danas = DateTime.Today;
        return View(new ClanarinaViewModel
        {
            DatumOd = danas,
            DatumDo = danas.AddMonths(1),
            Placeno = false
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ClanarinaViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await PopuniListeAsync(model.ClanId, model.GrupaId);
            return View(model);
        }

        var (ok, error) = await _clanarinaService.CreateAsync(MapToDto(model));
        if (!ok)
        {
            ModelState.AddModelError(string.Empty, error ?? "Greška pri čuvanju članarine.");
            await PopuniListeAsync(model.ClanId, model.GrupaId);
            return View(model);
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var (ok, error) = await _clanarinaService.DeleteAsync(id);
        if (!ok)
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

    private async Task PopuniListeAsync(string? izabraniClanId = null, int? izabranaGrupaId = null)
    {
        var clanovi = await _korisnikService.GetClanoviAsync();
        ViewBag.Clanovi = new SelectList(clanovi, "Id", "Prikaz", izabraniClanId);

        var grupe = await _grupaService.GetAllAsync();
        var stavkeGrupa = grupe.Select(g => new
        {
            g.Id,
            Prikaz = !string.IsNullOrWhiteSpace(g.PlesniStilNaziv)
                ? $"{g.Naziv} ({g.PlesniStilNaziv}) - {g.MesecnaCena}"
                : $"{g.Naziv} - {g.MesecnaCena}"
        });

        ViewBag.Grupe = new SelectList(stavkeGrupa, "Id", "Prikaz", izabranaGrupaId);
    }
}