using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PlesniStudioBLL.Services;
using PlesniStudioMVC.Models;

namespace PlesniStudioMVC.Controllers;

[Authorize]
{
    private readonly PlesniStilService _stilService;

    public PlesniStiloviController(PlesniStilService stilService)
    {
        _stilService = stilService;
    }

    public async Task<IActionResult> Index()
    {
        var stilovi = await _stilService.GetAllAsync();
        return View(stilovi.Select(MapToVm).ToList());
    }

    [HttpGet]
    [Authorize(Roles = "Admin,Trener")]
    public IActionResult Create()
    {
        return View(new PlesniStilViewModel { Aktivan = true });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Trener")]
    public async Task<IActionResult> Create(PlesniStilViewModel model)
    { 
        if (!ModelState.IsValid)
            return View(model);

        var (ok, error) = await _stilService.CreateAsync(MapToDto(model));
        if (!ok)
        {
            ModelState.AddModelError(string.Empty, error ?? "Greška pri čuvanju plesnog stila.");
            return View(model);
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    [Authorize(Roles = "Admin,Trener")]
    public async Task<IActionResult> Edit(int id)
    {
        var stil = await _stilService.GetByIdAsync(id);
        if (stil is null)
            return NotFound();

        return View(MapToVm(stil));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Trener")]
    public async Task<IActionResult> Edit(PlesniStilViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var (ok, error) = await _stilService.UpdateAsync(MapToDto(model));
        if (!ok)
        {
            ModelState.AddModelError(string.Empty, error ?? "Greška pri izmeni plesnog stila.");
            return View(model);
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Trener")]
    public async Task<IActionResult> Delete(int id)
    {
        var (ok, error) = await _stilService.DeleteAsync(id);
        if (!ok)
            TempData["Error"] = error;

        return RedirectToAction(nameof(Index));
    }
}