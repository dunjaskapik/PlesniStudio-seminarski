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

    public PrijaveController (
    {
        _prijavaService = prijavaService;
        _treningService = treningService;
        _korisnikService = korisnikService;
    }

    public async Task<IActionResult>Index(int? treningId, string? status)
    {
        var prijave = await _prijavaService.GetAllAsync();

        if (treningId.HasValue && treningId.Value > 0)
        {
            prijave = prijave.Where(p => p.TreningId == treningId.Value).ToList();
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            prijave = prijave.Where(p => p.Status == status).ToList();
        }
        var treninzi = await _treningService.GetAllAsync();
        var stavkeTreninga = treninzi.Select ( t=> new
        { 
            t.Id,
        });

        ViewBag.FilterTreninzi = new SelectList(stavkeTreninga, "Id", "Prikaz", treningId);
        ViewBag.IzabraniStatus = status;

        return View(prijave.Select(MapToVm).ToList());
    }

    [HttpGet]
   public async Task<IActionResult>Create()
    {
        await PopuniListeAsync();
        return View(new PrijavaViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PrijavaViewModel model)
    {
        if (string.IsNullOrWhiteSpace(model.ClanId) || model.TreningId <= 0)
        {
            ModelState.AddModelError(string.Empty, "Izaberi člana i trening.");
            await PopuniListeAsync(model.ClanId, model.TreningId);
            return View(model);
        }

        var (ok, error) = await _prijavaService.CreateAsync(model.ClanId, model.TreningId);
        if(!ok)
        {
            ModelState.AddModelError(string.Empty, error ?? "Greška pri čuvanju prijave.");
            await PopuniListeAsync(model.ClanId, model.TreningId);
            return View(model);
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> PromeniStatus (int id, string status)
    {
        var (ok, error) = await _prijavaService.UpdateStatusAsync(id, status);
        if(!ok)
            TempData["Error"] = error;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult>Delete(int id)
    {
        var (ok, error) = await _prijavaService.DeleteAsync(id);
        if(!ok)
            TempData["Error"] = error;

        return RedirectToAction(nameof(Index));
    }

    private async Task PopuniListeAsync(string? izabraniClanId = null, int? izabraniTreningId = null)
    {
        var clanovi = await _korisnikService.GetClanoviAsync();
        ViewBag.Clanovi = new SelectList(clanovi, "Id", "Prikaz", izabraniClanId);

        var treninzi = await _treningService.GetAllAsync();
        var stavkeTreninga = treninzi.Select(t => new
        {
            t.Id,
            Prikaz = $"{t.DatumVremePocetka:dd.MM.yyyy HH:mm} - {(string.IsNullOrWhiteSpace(t.GrupaNaziv) ? "Grupa" : t.GrupaNaziv)} ({t.Sala})"
        });

        ViewBag.Treninzi = new SelectList(stavkeTreninga, "Id", "Prikaz", izabraniTreningId);

    private static PrijavaViewModel MapToVm(PrijavaNaTreningDto dto) => new()
}
