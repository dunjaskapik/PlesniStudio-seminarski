using System.Diagnostics;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using PlesniStudioBLL.Services;
using PlesniStudioMVC.Models;

namespace PlesniStudioMVC.Controllers;

public class HomeController : Controller
{
    private readonly PlesniStilService _plesniStilService;
    private readonly GrupaService _grupaService;
    private readonly TreningService _treningService;
    private readonly PrijavaNaTreningService _prijavaService;
    private readonly ClanarinaService _clanarinaService;

    public HomeController(
        PlesniStilService plesniStilService,
        GrupaService grupaService,
        TreningService treningService,
        PrijavaNaTreningService prijavaService,
        ClanarinaService clanarinaService)
    {
        _plesniStilService = plesniStilService;
        _grupaService = grupaService;
        _treningService = treningService;
        _prijavaService = prijavaService;
        _clanarinaService = clanarinaService;
    }

    public async Task<IActionResult> Index()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            ViewBag.BrojStilova = (await _plesniStilService.GetAllAsync()).Count;

            var grupe = await _grupaService.GetAllAsync();
            var treninzi = await _treningService.GetAllAsync();
            var prijave = await _prijavaService.GetAllAsync();
            var clanarine = await _clanarinaService.GetAllAsync();

            ViewBag.BrojGrupa = grupe.Count;
            ViewBag.BrojTreninga = treninzi.Count;

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

            if (User.IsInRole("Admin"))
            {
                ViewBag.BrojPrijava = prijave.Count;
                ViewBag.BrojClanarina = clanarine.Count;
            }
            else if (User.IsInRole("Trener"))
            {
                var mojeGrupeIds = grupe.Where(g => g.TrenerId == userId).Select(g => g.Id).ToHashSet();
                var mojiTreninziIds = treninzi.Where(t => mojeGrupeIds.Contains(t.GrupaId)).Select(t => t.Id).ToHashSet();

                ViewBag.BrojPrijava = prijave.Count(p => mojiTreninziIds.Contains(p.TreningId));
                ViewBag.BrojClanarina = clanarine.Count(c => mojeGrupeIds.Contains(c.GrupaId));
            }
            else
            {
                ViewBag.BrojPrijava = prijave.Count(p => p.ClanId == userId);
                ViewBag.BrojClanarina = clanarine.Count(c => c.ClanId == userId);
            }
        }

        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}