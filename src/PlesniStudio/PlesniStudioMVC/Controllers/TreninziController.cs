using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PlesniStudioBLL.Services;
using PlesniStudioDAL.Entities;

namespace PlesniStudioMVC.Controllers;

public class TreninziController : Controller
{
    private readonly TreningService _treningService;
    private readonly GrupaService _grupaService;

    public TreninziController( TreningService treningService, GrupaService grupaService)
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

        await PopuniGrupeAsync(grupaId);
        ViewBag.IzabranaGrupaId = grupaId;

        return View(treninzi);
    }

    [HttpGet]
    [Authorize(Roles = "Admin,Trener")]
    public async Task<IActionResult>Create()
    {
        await PopuniGrupeAsync();
        return View(new Trening
        {
            DatumVremePocetka = DateTime.Now.AddDays(1).Date.AddHours(18),
            MaxBrojClanova=15

        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Trener")]
    public async Task<IActionResult> Create (Trening trening)
    {
        if (!ModelState.IsValid)
        {
            await PopuniGrupeAsync(trening.GrupaId);
            return View(trening);
        }

        var (ok, error) = await _treningService.CreateAsync(trening);
        if(!ok)
        {
            ModelState.AddModelError(string.Empty, error ?? "Greška pri čuvanju treninga.");
            await PopuniGrupeAsync(trening.GrupaId);
            return View(trening);
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    [Authorize(Roles = "Admin,Trener")]
    public async Task <IActionResult> Edit(int id)
    {
        var trening = await _treningService.GetByIdAsync(id);
        if (trening is null)
            return NotFound();

        await PopuniGrupeAsync(trening.GrupaId);
        return View(trening);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Trener")]
    public async Task<IActionResult> Edit(Trening trening)
    {
        if (!ModelState.IsValid)
        {
            await PopuniGrupeAsync(trening.GrupaId);
            return View(trening);
        }

        var (ok, error) = await _treningService.UpdateAsync(trening);
        if (!ok)
        {
            ModelState.AddModelError(string.Empty, error ?? "Greška pri izmeni treninga.");
            await PopuniGrupeAsync(trening.GrupaId);
            return View(trening);
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Trener")]
    public async Task<IActionResult> Delete (int id)
    {
        var (ok, error) = await _treningService.DeleteAsync(id);
        if (!ok)
            TempData["Error"] = error;

        return RedirectToAction(nameof(Index));

    }

    private async Task PopuniGrupeAsync(int? izabranaGrupaId = null)
    {
        var grupe = await _grupaService.GetAllAsync();
        var stavke = grupe.Select(g => new
        {
            g.Id,
            Prikaz = g.PlesniStil is not null ? $"{g.Naziv} ({g.PlesniStil.Naziv})" : g.Naziv
        });

        ViewBag.Grupe=new SelectList(stavke, "Id", "Prikaz", izabranaGrupaId);
    }
}