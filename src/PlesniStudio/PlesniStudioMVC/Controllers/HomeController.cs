using Microsoft.AspNetCore.Mvc;
using PlesniStudioBLL.Services;
using PlesniStudioMVC.Models;
using System.Diagnostics;

namespace PlesniStudioMVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly PlesniStilService _stilService;
        private readonly GrupaService _grupaService;
        private readonly TreningService _treningService;
        private readonly PrijavaNaTreningService _prijavaService;
        private readonly ClanarinaService _clanarinaService;

        public HomeController( PlesniStilService stilService, GrupaService grupaService, TreningService treningService, PrijavaNaTreningService prijavaService, ClanarinaService clanarinaService)
        {
            _stilService = stilService;
            _grupaService = grupaService;
            _treningService = treningService;
            _prijavaService = prijavaService;
            _clanarinaService = clanarinaService;
        }
        public async Task<IActionResult> Index()
        {
            if (User.Identity?.IsAuthenticated != true)
            {
                return RedirectToAction("Dobrodosli", "Nalog");
            }

            var stilovi = await _stilService.GetAllAsync();
            var grupe = await _grupaService.GetAllAsync();
            var treninzi = await _treningService.GetAllAsync();
            var prijave = await _prijavaService.GetAllAsync();
            var clanarine= await _clanarinaService.GetAllAsync();

            ViewBag.BrojStilova = stilovi.Count;
            ViewBag.BrojGrupa = grupe.Count;
            ViewBag.BrojTreninga = treninzi.Count;
            ViewBag.BrojPrijava = prijave.Count;
            ViewBag.BrojClanarina = clanarine.Count;

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
