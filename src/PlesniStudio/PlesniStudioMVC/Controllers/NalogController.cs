using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PlesniStudioDAL.Entities;

namespace PlesniStudioMVC.Controllers;

public class NalogController : Controller
{
    private readonly UserManager<User> _userManager;
    private readonly SignInManager<User> _signInManager;

    public NalogController(UserManager<User> userManager, SignInManager<User> signInManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult Dobrodosli()
    {
        if (User.Identity?.IsAuthenticated==true)
            {
            return RedirectToAction("Index", "Home");
        }
        return View();
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult Prijava()
    {
        return View();
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Prijava(string email, string lozinka)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(lozinka))
        {
            ModelState.AddModelError(string.Empty, "Unesi email i lozinku.");
            return View();
        }

        var result = await _signInManager.PasswordSignInAsync(email.Trim(), lozinka, isPersistent: false, lockoutOnFailure: false);
        if (result.Succeeded)
        {
            return RedirectToAction("Index", "Home");
        }

        ModelState.AddModelError(string.Empty, "Neispravan email ili lozinka.");
        return View();
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult Registracija()
    {
        return View();
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult>Registracija(string ime, string prezime, string email, string lozinka)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(lozinka))
        {
            ModelState.AddModelError(string.Empty, "Email i lozinka su obavezni:");
            return View();
        }

        var korisnik = new User
        {
            UserName = email.Trim(),
            Email = email.Trim(),
            Ime = ime?.Trim(),
            Prezime = prezime?.Trim()
        };

        var rezultat = await _userManager.CreateAsync(korisnik, lozinka);
        if(!rezultat.Succeeded)
        {
            foreach (var greska in rezultat.Errors) 
            {
                ModelState.AddModelError(string.Empty, greska.Description);
            }
            return View();
        }

        await _userManager.AddToRoleAsync(korisnik, "Clan");
        await _signInManager.SignInAsync(korisnik, isPersistent: false);

        return RedirectToAction("Index", "Home");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult>Odjava()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }
}
