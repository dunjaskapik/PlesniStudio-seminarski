using System.Globalization;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PlesniStudioBLL.DTOs;
using PlesniStudioBLL.Services;
using PlesniStudioMVC.Models;

namespace PlesniStudioMVC.Controllers;

[Authorize]
public class PrijaveController : Controller
{
    private readonly PrijavaNaTreningService _prijavaService;
    private readonly TreningService _treningService;
    private readonly GrupaService _grupaService;
    private readonly KorisnikService _korisnikService;

    public PrijaveController(
        PrijavaNaTreningService prijavaService,
        TreningService treningService,
        GrupaService grupaService,
        KorisnikService korisnikService)
    {
        _prijavaService = prijavaService;
        _treningService = treningService;
        _grupaService = grupaService;
        _korisnikService = korisnikService;
    }

    public async Task<IActionResult> Index(int? treningId, string? status)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

        var prijave = User.IsInRole("Admin")
            ? await _prijavaService.GetAllAsync()
            : User.IsInRole("Trener")
                ? await _prijavaService.GetByTrenerAsync(userId)
                : await _prijavaService.GetByClanAsync(userId);

        if (treningId.HasValue && treningId.Value > 0)
            prijave = prijave.Where(p => p.TreningId == treningId.Value).ToList();

        if (!string.IsNullOrWhiteSpace(status))
            prijave = prijave.Where(p => p.Status == status).ToList();

        var treninzi = await _treningService.GetAllAsync();
        var stavkeTreninga = treninzi.Select(t => new
        {
            t.Id,
            Prikaz = $"{t.DatumVremePocetka:dd.MM.yyyy HH:mm} - {(string.IsNullOrWhiteSpace(t.GrupaNaziv) ? "Grupa" : t.GrupaNaziv)} ({t.Sala})"
        });

        ViewBag.FilterTreninzi = new SelectList(stavkeTreninga, "Id", "Prikaz", treningId);
        ViewBag.IzabraniStatus = status;

        return View(prijave.Select(MapToVm).ToList());
    }

    [HttpGet]
    [Authorize(Roles = "Admin,Clan")]
    public async Task<IActionResult> Create()
    {
        await PopuniListeAsync();
        return View(new PrijavaViewModel
        {
            Mesec = DateTime.Today.ToString("yyyy-MM")
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Clan")]
    public async Task<IActionResult> Create(PrijavaViewModel model)
    {
        string? clanId = User.IsInRole("Admin")
            ? model.ClanId
            : User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(clanId) || model.GrupaId <= 0 || string.IsNullOrWhiteSpace(model.Mesec))
        {
            ModelState.AddModelError(string.Empty, "Izaberi člana, grupu i mesec.");
            await PopuniListeAsync(model.ClanId, model.GrupaId);
            return View(model);
        }

        if (!DateTime.TryParseExact(model.Mesec + "-01", "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var datumMeseca))
        {
            ModelState.AddModelError(string.Empty, "Neispravan format meseca.");
            await PopuniListeAsync(model.ClanId, model.GrupaId);
            return View(model);
        }

        var (ok, error, kreirano) = await _prijavaService.CreateZaGrupuMesecAsync(
            clanId,
            model.GrupaId,
            datumMeseca.Year,
            datumMeseca.Month);

        if (!ok)
        {
            ModelState.AddModelError(string.Empty, error ?? "Greška pri čuvanju prijave.");
            await PopuniListeAsync(model.ClanId, model.GrupaId);
            return View(model);
        }

        TempData["Success"] = error ?? $"Uspešna mesečna prijava — prijavljeni ste na {kreirano} termina u izabranom mesecu.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Trener")]
    public async Task<IActionResult> PromeniStatus(int id, string status)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
        if (User.IsInRole("Trener") && !User.IsInRole("Admin") && !await _prijavaService.MozeUpravljatiTrenerAsync(id, userId))
            return Forbid();

        var (ok, error) = await _prijavaService.UpdateStatusAsync(id, status);
        if (!ok)
            TempData["Error"] = error;

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var prijava = await _prijavaService.GetByIdAsync(id);
        if (prijava is null)
            return NotFound();

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

        if (!User.IsInRole("Admin"))
        {
            if (User.IsInRole("Trener"))
            {
                if (!await _prijavaService.MozeUpravljatiTrenerAsync(id, userId))
                    return Forbid();
            }
            else if (prijava.ClanId != userId)
            {
                return Forbid();
            }
        }

        var (ok, error) = await _prijavaService.DeleteAsync(id);
        if (!ok)
            TempData["Error"] = error;

        return RedirectToAction(nameof(Index));
    }

    private async Task PopuniListeAsync(string? izabraniClanId = null, int? izabraniGrupaId = null)
    {
        if (User.IsInRole("Admin"))
        {
            var clanovi = await _korisnikService.GetClanoviAsync();
            ViewBag.Clanovi = new SelectList(clanovi, "Id", "Prikaz", izabraniClanId);
        }

        var grupe = await _grupaService.GetAllAsync();
        var stavkeGrupa = grupe.Select(g => new
        {
            g.Id,
            Prikaz = !string.IsNullOrWhiteSpace(g.PlesniStilNaziv)
                ? $"{g.Naziv} ({g.PlesniStilNaziv})"
                : g.Naziv
        });

        ViewBag.Grupe = new SelectList(stavkeGrupa, "Id", "Prikaz", izabraniGrupaId);
    }

    private static PrijavaViewModel MapToVm(PrijavaNaTreningDto dto) => new()
    {
        Id = dto.Id,
        ClanId = dto.ClanId,
        ClanPrikaz = dto.ClanPrikaz,
        TreningId = dto.TreningId,
        GrupaNaziv = dto.GrupaNaziv,
        DatumVremePocetka = dto.DatumVremePocetka,
        Sala = dto.Sala,
        VremePrijave = dto.VremePrijave,
        Status = dto.Status
    };
}