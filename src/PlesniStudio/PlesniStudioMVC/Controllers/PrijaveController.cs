using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PlesniStudioBLL.DTOs;
using PlesniStudioBLL.Services;
using PlesniStudioMVC.Models;

namespace PlesniStudioMVC.Controllers;

public class PrijaveController : Controller
{
    private readonly PrijavaNaTreningService _prijavaService;
    private readonly TreningService _treningService;
    private readonly KorisnikService _korisnikService;

    public PrijaveController(
    {
        _prijavaService = prijavaService;
        _treningService = treningService;
        _korisnikService = korisnikService;
    }

    public async Task<IActionResult> Index(int? treningId, string? status)
    {
        List<PrijavaNaTreningDto> prijave;

        if (treningId.HasValue && treningId.Value > 0)
        {
            prijave = prijave.Where(p => p.TreningId == treningId.Value).ToList();
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            prijave = prijave.Where(p => p.Status == status).ToList();
        }
        var treninzi = await _treningService.GetAllAsync();
        var stavkeTreninga = treninzi.Select(t => new
        { 
            t.Id,
        });

        ViewBag.FilterTreninzi = new SelectList(stavkeTreninga, "Id", "Prikaz", treningId);
        ViewBag.IzabraniStatus = status;

        return View(prijave.Select(MapToVm).ToList());
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await PopuniListeAsync();
        return View(new PrijavaViewModel
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PrijavaViewModel model)
    {
        string? clanId = User.IsInRole("Clan")
        {
            ModelState.AddModelError(string.Empty, "Izaberi člana, grupu i mesec.");
            await PopuniListeAsync(model.ClanId, model.GrupaId);
            return View(model);
        }

        if (!DateTime.TryParseExact(model.Mesec + "-01", "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var datumMeseca))
        {
            ModelState.AddModelError(string.Empty, error ?? "Greška pri čuvanju prijave.");
            await PopuniListeAsync(model.ClanId, model.GrupaId);
            return View(model);
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Trener")]
    {
        var (ok, error) = await _prijavaService.UpdateStatusAsync(id, status);
        if (!ok)
            TempData["Error"] = error;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var (ok, error) = await _prijavaService.DeleteAsync(id);
        if (!ok)
            TempData["Error"] = error;

        return RedirectToAction(nameof(Index));
    }


    {
        var clanovi = await _korisnikService.GetClanoviAsync();
        ViewBag.Clanovi = new SelectList(clanovi, "Id", "Prikaz", izabraniClanId);

        var grupe = await _grupaService.GetAllAsync();
        var stavkeGrupa = grupe.Select(g => new
        {
            g.Id,
            Prikaz = !string.IsNullOrWhiteSpace(g.PlesniStilNaziv)
        });

        ViewBag.Grupe = new SelectList(stavkeGrupa, "Id", "Prikaz", izabraniGrupaId);

    private static PrijavaViewModel MapToVm(PrijavaNaTreningDto dto) => new()
}