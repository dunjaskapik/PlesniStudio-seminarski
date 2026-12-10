using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PlesniStudioBLL.Services;
using PlesniStudioDAL.Data;
using PlesniStudioDAL.Entities;
using System.Reflection.Metadata.Ecma335;

public class GrupeController : Controller
{
    private readonly GrupaService _grupaService;
    private readonly PlesniStilService _stilService;
    private readonly PlesniStudioDbContext _context;

    public GrupeController (
        GrupaService grupaService,
        PlesniStilService stilService,
        PlesniStudioDbContext context)
    {
        _grupaService = grupaService;
        _stilService = stilService;
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var grupe = await _grupaService.GetAllAsync();
        return View(grupe);
    }

    [HttpGet]
    [Authorize(Roles = "Admin,Trener")]
    public async Task<IActionResult> Create()
    {
     await PopuniPadajuceListeAsync();
    return View(new Grupa { Aktivna = true, MaxKapacitet = 20 });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Trener")]
    public async Task<IActionResult>Create(Grupa grupa)
    { 
        if (!ModelState.IsValid)
        {
            await PopuniPadajuceListeAsync(grupa.PlesniStilId, grupa.TrenerId);
            return View(grupa);
        }

        var (ok, error) = await _grupaService.CreateAsync( grupa);
        if(!ok)
        {
            ModelState.AddModelError(string.Empty, error ?? "Greška pri čuvanju grupe.");
            await PopuniPadajuceListeAsync(grupa.PlesniStilId, grupa.TrenerId);
            return View(grupa);
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    [Authorize(Roles = "Admin,Trener")]
    public async Task<IActionResult> Edit (int id)
    { 
     var grupa = await _grupaService.GetByIdAsync(id);
        if (grupa is null)
            return NotFound();

        await PopuniPadajuceListeAsync(grupa.PlesniStilId, grupa.TrenerId);
        return View(grupa);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Trener")]
    public async Task<IActionResult> Edit(Grupa grupa)
    { 
        if (!ModelState.IsValid)
        {
            await PopuniPadajuceListeAsync(grupa.PlesniStilId, grupa.TrenerId);
            return View(grupa);
        }

        var (ok, error) = await _grupaService.UpdateAsync(grupa);
        if(!ok)
        {
            ModelState.AddModelError(string.Empty, error ?? "Greška pri izmeni grupe.");
            await PopuniPadajuceListeAsync(grupa.PlesniStilId, grupa.TrenerId);
            return View(grupa);
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Trener")]
    public async Task<IActionResult>Delete (int id)
    {
        var (ok, error) = await _grupaService.DeleteAsync(id);
            if (!ok)
            TempData["Error"] = error;

        return RedirectToAction(nameof(Index));
    }

    private async Task PopuniPadajuceListeAsync(int? izabraniStilId = null, string? izabraniTrenerId = null)
    {
    var stilovi = await _stilService.GetAllAsync();
    ViewBag.PlesniStilovi = new SelectList(stilovi, "Id", "Naziv", izabraniStilId);

    var korisnici = await _context.Users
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

    var opcijeTrenera = korisnici.Select(u => new
    {
        u.Id,
        PunoIme = string.IsNullOrWhiteSpace($"{u.Ime} {u.Prezime}".Trim())
            ? u.UserName
            : $"{u.Ime} {u.Prezime}".Trim()
    });

    ViewBag.Treneri = new SelectList(opcijeTrenera, "Id", "PunoIme", izabraniTrenerId);
}
}