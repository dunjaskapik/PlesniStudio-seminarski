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

    public async Task<IActionResult> Index()
    {
        var treninzi = await _treningService.GetAllAsync();
        return View(treninzi);
    }

    [HttpGet]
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