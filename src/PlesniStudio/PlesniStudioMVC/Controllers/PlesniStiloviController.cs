using Microsoft.AspNetCore.Mvc;
using PlesniStudioBLL.Services;
using PlesniStudioDAL.Entities;

namespace PlesniStudioMVC.Controllers;

public class PlesniStiloviController: Controller
{
    private readonly PlesniStilService _stilService;

    public PlesniStiloviController(PlesniStilService stilService)
    {
        _stilService = stilService;
    }

    public async Task <IActionResult>Index()
    {
        var stilovi = await _stilService.GetAllAsync();
        return View(stilovi);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new PlesniStil { Aktivan = true });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult>Create (PlesniStil stil)
    { 
        if (!ModelState.IsValid)
          return View(stil);

        var (ok, error) = await _stilService.CreateAsync(stil);
        if(!ok)
        {
            ModelState.AddModelError(string.Empty, error ?? "Greška pri čuvanju plesnog stila.");
            return View(stil);

        }

        return RedirectToAction(nameof(Index));
    }
}
