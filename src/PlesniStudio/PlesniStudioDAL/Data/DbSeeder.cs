using Microsoft.AspNetCore.Identity;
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

        foreach(var  uloga in uloge)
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
                Prezime="Studija"
            };

            var result = await userManager.CreateAsync(admin, "Admin123!");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(admin, "Admin");
            }

        }
    }
}