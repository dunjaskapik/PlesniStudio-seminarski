using Microsoft.AspNetCore.Authorization;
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
    [Authorize(Roles = "Admin,Trener")]
    public IActionResult Create()
    {
        return View(new PlesniStil { Aktivan = true });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Trener")]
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

    [HttpGet]
    [Authorize(Roles = "Admin,Trener")]
    public async Task <IActionResult> Edit (int id)
    {
        var stil = await _stilService.GetByIdAsync(id);
        if (stil is null)
            return NotFound();

        return View(stil);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Trener")]
    public async Task<IActionResult> Edit(PlesniStil stil)
    {
        if (!ModelState.IsValid)
            return View(stil);

        var (ok, error) = await _stilService.UpdateAsync(stil);
        if(!ok)
        {
            ModelState.AddModelError(string.Empty, error ?? "Greška pri izmeni plesnog stila.");
            return View(stil);
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Trener")]
    public async Task<IActionResult>Delete(int id) 
    {
        var (ok,error)=await _stilService.DeleteAsync(id);
        if(!ok)
            TempData["Error"] = error;

        return RedirectToAction(nameof(Index));
    }
}
