using Microsoft.AspNetCore.Mvc;
using PlesniStudioBLL.Services;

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
}
