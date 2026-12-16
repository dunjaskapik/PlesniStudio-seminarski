using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PlesniStudioDAL.Entities;

namespace PlesniStudioDAL.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();

        string[] uloge = ["Admin", "Trener", "Clan"];

        foreach (var uloga in uloge)
        {
            if (!await roleManager.RoleExistsAsync(uloga))
            {
                await roleManager.CreateAsync(new IdentityRole(uloga));
            }
        }

        const string adminEmail = "admin@pulsedance.local";
        var admin = await userManager.FindByEmailAsync(adminEmail);

        if (admin is null)
        {
            admin = new User
            {
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true,
                Ime = "Admin",
                Prezime = "Studija"
            };

            var result = await userManager.CreateAsync(admin, "Admin123!");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(admin, "Admin");
            }
        }

        // Automatska popravka uloge za naloge trenera
        var sviKorisnici = await userManager.Users.ToListAsync();
        foreach (var korisnik in sviKorisnici)
        {
            if (!string.IsNullOrWhiteSpace(korisnik.Email) &&
                korisnik.Email.Contains(".trener@", StringComparison.OrdinalIgnoreCase))
            {
                if (await userManager.IsInRoleAsync(korisnik, "Clan"))
                {
                    await userManager.RemoveFromRoleAsync(korisnik, "Clan");
                }

                if (!await userManager.IsInRoleAsync(korisnik, "Trener"))
                {
                    await userManager.AddToRoleAsync(korisnik, "Trener");
                }
            }
        }
    }
}