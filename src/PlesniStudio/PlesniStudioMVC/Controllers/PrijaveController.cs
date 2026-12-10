using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PlesniStudioBLL.Services;
using PlesniStudioDAL.Data;

namespace PlesniStudioMVC.Controllers;

public class PrijaveController : Controller
{
    private readonly PrijavaNaTreningService _prijavaService;
    private readonly TreningService _treningService;
    private readonly PlesniStudioDbContext _context;

    public PrijaveController (PrijavaNaTreningService prijavaService, TreningService treningService, PlesniStudioDbContext context)
    {
        _prijavaService = prijavaService;
        _treningService = treningService;
        _context = context;
    }

    public async Task<IActionResult>Index(int? treningId, string? status)
    {
        var prijave = await _prijavaService.GetAllAsync();

        if(treningId.HasValue && treningId.Value>0)
        {
            prijave = prijave.Where(p => p.TreningId == treningId.Value).ToList();
        }

        if(!string.IsNullOrWhiteSpace(status))
        {
            prijave = prijave.Where(p => p.Status == status).ToList();
        }
        var treninzi = await _treningService.GetAllAsync();
        var stavkeTreninga = treninzi.Select ( t=> new
        { t.Id,
        Prikaz = $"{t.DatumVremePocetka:dd.MM.yyyy HH:mm} - {(t.Grupa?.Naziv ?? "Grupa")} ({t.Sala})"
        });

        ViewBag.FilterTreninzi = new SelectList(stavkeTreninga, "Id", "Prikaz", treningId);
        ViewBag.IzabraniStatus = status;

        return View(prijave);
    }

    [HttpGet]
   public async Task<IActionResult>Create()
    {
        await PopuniListeAsync();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(string clanId, int treningId)
    {
        if (string.IsNullOrWhiteSpace(clanId) || treningId <= 0)
        {
            ModelState.AddModelError(string.Empty, "Izaberi člana i trening.");
            await PopuniListeAsync(clanId, treningId);
            return View();
        }

        var (ok, error) = await _prijavaService.CreateAsync(clanId, treningId);
        if(!ok)
        {
            ModelState.AddModelError(string.Empty, error ?? "Greška pri čuvanju prijave.");
            await PopuniListeAsync(clanId, treningId);
            return View();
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

    private async Task PopuniListeAsync(string?izabraniClanId=null, int? izabraniTreningId=null)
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

        var clanovi= clanoviRaw.Select(u=> new
        {
            u.Id,
            PunoIme = string.IsNullOrWhiteSpace($"{u.Ime} {u.Prezime}".Trim())
                ? u.UserName
                : $"{u.Ime} {u.Prezime}".Trim()
        });

        ViewBag.Clanovi = new SelectList(clanovi, "Id", "PunoIme", izabraniClanId);

        var treninzi = await _treningService.GetAllAsync();
        var stavkeTreninga = treninzi.Select(t=> new
        {
            t.Id,
            Prikaz = $"{t.DatumVremePocetka:dd.MM.yyyy HH:mm} - {(t.Grupa?.Naziv ?? "Grupa")} ({t.Sala})"
        });

        ViewBag.Treninzi = new SelectList(stavkeTreninga, "Id", "Prikaz", izabraniTreningId);

    }
}
