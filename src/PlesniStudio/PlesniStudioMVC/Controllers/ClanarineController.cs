using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PlesniStudioBLL.DTOs;
using PlesniStudioBLL.Services;
using PlesniStudioMVC.Models;

namespace PlesniStudioMVC.Controllers;

[Authorize]
public class ClanarineController : Controller
{
    private readonly ClanarinaService _clanarinaService;
    private readonly GrupaService _grupaService;
    private readonly KorisnikService _korisnikService;

    public ClanarineController(
        ClanarinaService clanarinaService,
        GrupaService grupaService,
        KorisnikService korisnikService)
    {
        _clanarinaService = clanarinaService;
        _grupaService = grupaService;
        _korisnikService = korisnikService;
    }

    public async Task<IActionResult> Index(int? grupaId, string? status)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

        var clanarine = User.IsInRole("Admin")
            ? await _clanarinaService.GetAllAsync()
            : User.IsInRole("Trener")
                ? await _clanarinaService.GetByTrenerAsync(userId)
                : await _clanarinaService.GetByClanAsync(userId);

        if (grupaId.HasValue && grupaId.Value > 0)
            clanarine = clanarine.Where(c => c.GrupaId == grupaId.Value).ToList();

        if (status == "placeno")
            clanarine = clanarine.Where(c => c.Placeno).ToList();
        else if (status == "neplaceno")
            clanarine = clanarine.Where(c => !c.Placeno).ToList();

        var grupe = await _grupaService.GetAllAsync();
        if (User.IsInRole("Trener") && !User.IsInRole("Admin"))
            grupe = grupe.Where(g => g.TrenerId == userId).ToList();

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
    [Authorize(Roles = "Admin,Trener")]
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
    [Authorize(Roles = "Admin,Trener")]
    public async Task<IActionResult> Create(ClanarinaViewModel model)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
        if (User.IsInRole("Trener") && !User.IsInRole("Admin") &&
            !await _clanarinaService.MozeUpravljatiTrenerAsync(model.ClanId, model.GrupaId, userId))
        {
            return Forbid();
        }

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
    [Authorize(Roles = "Admin,Trener")]
    public async Task<IActionResult> Delete(int id)
    {
        var clanarina = await _clanarinaService.GetByIdAsync(id);
        if (clanarina is null)
            return NotFound();

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
        if (User.IsInRole("Trener") && !User.IsInRole("Admin") &&
            !await _clanarinaService.MozeUpravljatiTrenerAsync(clanarina.ClanId, clanarina.GrupaId, userId))
        {
            return Forbid();
        }

        var (ok, error) = await _clanarinaService.DeleteAsync(id);
        if (!ok)
            TempData["Error"] = error;

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Trener")]
    public async Task<IActionResult> OznaciPlaceno(int id)
    {
        var clanarina = await _clanarinaService.GetByIdAsync(id);
        if (clanarina is null)
            return NotFound();

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
        if (User.IsInRole("Trener") && !User.IsInRole("Admin") &&
            !await _clanarinaService.MozeUpravljatiTrenerAsync(clanarina.ClanId, clanarina.GrupaId, userId))
        {
            return Forbid();
        }

        await _clanarinaService.OznaciKaoPlacenoAsync(id);
        return RedirectToAction(nameof(Index));
    }

    private async Task PopuniListeAsync(string? izabraniClanId = null, int? izabranaGrupaId = null)
    {
        var clanovi = await _korisnikService.GetClanoviAsync();
        var grupe = await _grupaService.GetAllAsync();

        if (User.IsInRole("Trener") && !User.IsInRole("Admin"))
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            grupe = grupe.Where(g => g.TrenerId == userId).ToList();
            clanovi = await _clanarinaService.GetClanoviPrijavljeniKodTreneraAsync(userId, clanovi);
        }

        ViewBag.Clanovi = new SelectList(clanovi, "Id", "Prikaz", izabraniClanId);

        var stavkeGrupa = grupe.Select(g => new
        {
            g.Id,
            Prikaz = !string.IsNullOrWhiteSpace(g.PlesniStilNaziv)
                ? $"{g.Naziv} ({g.PlesniStilNaziv}) - {g.MesecnaCena}"
                : $"{g.Naziv} - {g.MesecnaCena}"
        });

        ViewBag.Grupe = new SelectList(stavkeGrupa, "Id", "Prikaz", izabranaGrupaId);
    }

    private static ClanarinaViewModel MapToVm(ClanarinaDto dto) => new()
    {
        Id = dto.Id,
        ClanId = dto.ClanId,
        ClanPrikaz = dto.ClanPrikaz,
        GrupaId = dto.GrupaId,
        GrupaNaziv = dto.GrupaNaziv,
        PlesniStilNaziv = dto.PlesniStilNaziv,
        DatumOd = dto.DatumOd,
        DatumDo = dto.DatumDo,
        Iznos = dto.Iznos,
        Placeno = dto.Placeno,
        DatumUplate = dto.DatumUplate,
    };

    private static ClanarinaDto MapToDto(ClanarinaViewModel vm) => new()
    {
        Id = vm.Id,
        ClanId = vm.ClanId,
        GrupaId = vm.GrupaId,
        DatumOd = vm.DatumOd,
        DatumDo = vm.DatumDo,
        Iznos = vm.Iznos,
        Placeno = vm.Placeno,
        DatumUplate = vm.DatumUplate,
    };
}