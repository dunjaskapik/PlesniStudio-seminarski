using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PlesniStudioBLL.DTOs;
using PlesniStudioBLL.Services;
using PlesniStudioMVC.Models;

namespace PlesniStudioMVC.Controllers;

[Authorize]
public class TreninziController : Controller
{
    private readonly TreningService _treningService;
    private readonly GrupaService _grupaService;

    public TreninziController(TreningService treningService, GrupaService grupaService)
    {
        _treningService = treningService;
        _grupaService = grupaService;
    }

    public async Task<IActionResult> Index(int? grupaId)
    {
        var treninzi = await _treningService.GetAllAsync();

        if (grupaId.HasValue && grupaId.Value > 0)
        {
            treninzi = treninzi.Where(t => t.GrupaId == grupaId.Value).ToList();
        }

        await PopuniGrupeAsync(grupaId, samoSvojeZaTrenera: false);
        ViewBag.IzabranaGrupaId = grupaId;

        return View(treninzi.Select(MapToVm).ToList());
    }

    [HttpGet]
    [Authorize(Roles = "Admin,Trener")]
    public async Task<IActionResult> Create()
    {
        await PopuniGrupeAsync(samoSvojeZaTrenera: true);
        return View(new TreningViewModel
        {
            DatumVremePocetka = DateTime.Now.AddDays(1).Date.AddHours(18),
            MaxBrojClanova = 15
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Trener")]
    public async Task<IActionResult> Create(TreningViewModel model)
    {
        if (!await MozeUpravljatiGrupomAsync(model.GrupaId))
            return Forbid();

        if (!ModelState.IsValid)
        {
            await PopuniGrupeAsync(model.GrupaId, samoSvojeZaTrenera: true);
            return View(model);
        }

        var (ok, error) = await _treningService.CreateAsync(MapToDto(model));
        if (!ok)
        {
            ModelState.AddModelError(string.Empty, error ?? "Greška pri čuvanju treninga.");
            await PopuniGrupeAsync(model.GrupaId, samoSvojeZaTrenera: true);
            return View(model);
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    [Authorize(Roles = "Admin,Trener")]
    public async Task<IActionResult> Generisi()
    {
        await PopuniGrupeAsync(samoSvojeZaTrenera: true);
        return View(new GenerisiRasporedViewModel
        {
            DatumOd = DateTime.Today,
            DatumDo = DateTime.Today.AddMonths(1),
            VremePocetka = new TimeSpan(18, 0, 0),
            Sala = "Sala 1",
            MaxBrojClanova = 16
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Trener")]
    public async Task<IActionResult> Generisi(GenerisiRasporedViewModel model)
    {
        if (!await MozeUpravljatiGrupomAsync(model.GrupaId))
            return Forbid();

        if (!ModelState.IsValid)
        {
            await PopuniGrupeAsync(model.GrupaId, samoSvojeZaTrenera: true);
            return View(model);
        }

        var (ok, error, kreirano) = await _treningService.GenerisiRasporedAsync(
            model.GrupaId,
            model.DatumOd,
            model.DatumDo,
            model.VremePocetka,
            model.IzabraniDani,
            model.Sala,
            model.MaxBrojClanova);

        if (!ok)
        {
            ModelState.AddModelError(string.Empty, error ?? "Greška pri generisanju rasporeda.");
            await PopuniGrupeAsync(model.GrupaId, samoSvojeZaTrenera: true);
            return View(model);
        }

        TempData["Success"] = $"Uspešno je generisano {kreirano} treninga.";
        return RedirectToAction(nameof(Index), new { grupaId = model.GrupaId });
    }

    [HttpGet]
    [Authorize(Roles = "Admin,Trener")]
    public async Task<IActionResult> Edit(int id, int? grupaId)
    {
        var trening = await _treningService.GetByIdAsync(id);
        if (trening is null)
            return NotFound();

        if (!await MozeUpravljatiGrupomAsync(trening.GrupaId))
            return Forbid();

        await PopuniGrupeAsync(trening.GrupaId, samoSvojeZaTrenera: true);
        ViewBag.GrupaId = grupaId;
        return View(MapToVm(trening));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Trener")]
    public async Task<IActionResult> Edit(TreningViewModel model, int? grupaId)
    {
        var postojeci = await _treningService.GetByIdAsync(model.Id);
        if (postojeci is null)
            return NotFound();

        if (!await MozeUpravljatiGrupomAsync(postojeci.GrupaId) || !await MozeUpravljatiGrupomAsync(model.GrupaId))
            return Forbid();

        if (!ModelState.IsValid)
        {
            await PopuniGrupeAsync(model.GrupaId, samoSvojeZaTrenera: true);
            ViewBag.GrupaId = grupaId;
            return View(model);
        }

        var (ok, error) = await _treningService.UpdateAsync(MapToDto(model));
        if (!ok)
        {
            ModelState.AddModelError(string.Empty, error ?? "Greška pri izmeni treninga.");
            await PopuniGrupeAsync(model.GrupaId, samoSvojeZaTrenera: true);
            ViewBag.GrupaId = grupaId;
            return View(model);
        }

        return RedirectToAction(nameof(Index), new { grupaId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Trener")]
    public async Task<IActionResult> Delete(int id, int? grupaId)
    {
        var trening = await _treningService.GetByIdAsync(id);
        if (trening is null)
            return NotFound();

        if (!await MozeUpravljatiGrupomAsync(trening.GrupaId))
            return Forbid();

        var (ok, error) = await _treningService.DeleteAsync(id);
        if (!ok)
            TempData["Error"] = error;

        return RedirectToAction(nameof(Index), new { grupaId });
    }

    private async Task<bool> MozeUpravljatiGrupomAsync(int grupaId)
    {
        if (User.IsInRole("Admin"))
            return true;

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userId))
            return false;

        var grupa = await _grupaService.GetByIdAsync(grupaId);
        return grupa is not null && grupa.TrenerId == userId;
    }

    private async Task PopuniGrupeAsync(int? izabranaGrupaId = null, bool samoSvojeZaTrenera = false)
    {
        var grupe = await _grupaService.GetAllAsync();

        if (samoSvojeZaTrenera && User.IsInRole("Trener") && !User.IsInRole("Admin"))
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            grupe = grupe.Where(g => g.TrenerId == userId).ToList();
        }

        var stavke = grupe.Select(g => new
        {
            g.Id,
            Prikaz = !string.IsNullOrWhiteSpace(g.PlesniStilNaziv)
                ? $"{g.Naziv} ({g.PlesniStilNaziv})"
                : g.Naziv
        });

        ViewBag.Grupe = new SelectList(stavke, "Id", "Prikaz", izabranaGrupaId);
    }

    private static TreningViewModel MapToVm(TreningDto dto) => new()
    {
        Id = dto.Id,
        GrupaId = dto.GrupaId,
        GrupaNaziv = dto.GrupaNaziv,
        PlesniStilNaziv = dto.PlesniStilNaziv,
        DatumVremePocetka = dto.DatumVremePocetka,
        Sala = dto.Sala,
        MaxBrojClanova = dto.MaxBrojClanova
    };

    private static TreningDto MapToDto(TreningViewModel vm) => new()
    {
        Id = vm.Id,
        GrupaId = vm.GrupaId,
        DatumVremePocetka = vm.DatumVremePocetka,
        Sala = vm.Sala,
        MaxBrojClanova = vm.MaxBrojClanova
    };
}