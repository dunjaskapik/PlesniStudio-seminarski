using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Formatters;
using Microsoft.AspNetCore.Mvc.Rendering;
using PlesniStudioBLL.DTOs;
using PlesniStudioBLL.Services;
using PlesniStudioMVC.Models;
using System.Security.Claims;

namespace PlesniStudioMVC.Controllers;

[Authorize]
public class GrupeController : Controller
{
    private readonly GrupaService _grupaService;
    private readonly PlesniStilService _stilService;
    private readonly KorisnikService _korisnikService;

    public GrupeController(
        GrupaService grupaService,
        PlesniStilService stilService,
        KorisnikService korisnikService)
    {
        _grupaService = grupaService;
        _stilService = stilService;
        _korisnikService = korisnikService;
    }

    public async Task<IActionResult> Index()
    {
        var grupe = await _grupaService.GetAllAsync();
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
        ViewBag.MojeGrupeIds = grupe.Where(g => g.TrenerId == userId).Select(g => g.Id).ToHashSet();

        return View(grupe.Select(MapToVm).ToList());
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create()
    {
        await PopuniPadajuceListeAsync();
        return View(new GrupaViewModel { Aktivna = true, MaxKapacitet = 20 });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(GrupaViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await PopuniPadajuceListeAsync(model.PlesniStilId, model.TrenerId);
            return View(model);
        }

        var (ok, error) = await _grupaService.CreateAsync(MapToDto(model));
        if (!ok)
        {
            ModelState.AddModelError(string.Empty, error ?? "Greška pri čuvanju grupe.");
            await PopuniPadajuceListeAsync(model.PlesniStilId, model.TrenerId);
            return View(model);
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    [Authorize(Roles = "Admin,Trener")]
    public async Task<IActionResult> Edit(int id)
    {
        var grupa = await _grupaService.GetByIdAsync(id);
        if (grupa is null)
            return NotFound();

        await PopuniPadajuceListeAsync(grupa.PlesniStilId, grupa.TrenerId);
        return View(MapToVm(grupa));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Trener")]
    public async Task<IActionResult> Edit(GrupaViewModel model)
    {
        var postojeca = await _grupaService.GetByIdAsync(model.Id);
        if (postojeca is null)
            return NotFound();

        if (!MozeUpravljatiGrupom(postojeca))
            return Forbid();

        if (User.IsInRole("Trener") && !User.IsInRole("Admin"))
        {
            model.TrenerId = postojeca.TrenerId;
        }

        if (!ModelState.IsValid)
        {
            await PopuniPadajuceListeAsync(model.PlesniStilId, model.TrenerId);
            return View(model);
        }

        var (ok, error) = await _grupaService.UpdateAsync(MapToDto(model));
        if (!ok)
        {
            ModelState.AddModelError(string.Empty, error ?? "Greška pri izmeni grupe.");
            await PopuniPadajuceListeAsync(model.PlesniStilId, model.TrenerId);
            return View(model);
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var (ok, error) = await _grupaService.DeleteAsync(id);
        if (!ok)
            TempData["Error"] = error;

        return RedirectToAction(nameof(Index));
    }

    private bool MozeUpravljatiGrupom(GrupaDto grupa)
    {
        if (User.IsInRole("Admin"))
            return true;

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return !string.IsNullOrWhiteSpace(userId) && grupa.TrenerId == userId;
    }

    private async Task PopuniPadajuceListeAsync(int? izabraniStilId = null, string? izabraniTrenerId = null)
    {
        var stilovi = await _stilService.GetAllAsync();
        ViewBag.PlesniStilovi = new SelectList(stilovi, "Id", "Naziv", izabraniStilId);

        var treneri = await _korisnikService.GetTreneriAsync();
        ViewBag.Treneri = new SelectList(treneri, "Id", "Prikaz", izabraniTrenerId);
    }

    private static GrupaViewModel MapToVm(GrupaDto dto) => new()
    {
        Id = dto.Id,
        Naziv = dto.Naziv,
        PlesniStilId = dto.PlesniStilId,
        PlesniStilNaziv = dto.PlesniStilNaziv,
        TrenerId = dto.TrenerId,
        TrenerPrikaz = dto.TrenerPrikaz,
        MaxKapacitet = dto.MaxKapacitet,
        MesecnaCena = dto.MesecnaCena,
        Opis = dto.Opis,
        Aktivna = dto.Aktivna
    };

    private static GrupaDto MapToDto(GrupaViewModel vm) => new()
    {
        Id = vm.Id,
        Naziv = vm.Naziv,
        PlesniStilId = vm.PlesniStilId,
        TrenerId = vm.TrenerId,
        MaxKapacitet = vm.MaxKapacitet,
        MesecnaCena = vm.MesecnaCena,
        Opis = vm.Opis,
        Aktivna = vm.Aktivna
    };
}