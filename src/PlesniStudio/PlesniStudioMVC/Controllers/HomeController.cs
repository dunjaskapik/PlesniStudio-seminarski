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
            ViewBag.BrojGrupa = (await _grupaService.GetAllAsync()).Count;
            ViewBag.BrojTreninga = (await _treningService.GetAllAsync()).Count;
            ViewBag.BrojPrijava = (await _prijavaService.GetAllAsync()).Count;
            ViewBag.BrojClanarina = (await _clanarinaService.GetAllAsync()).Count;
        }

            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }