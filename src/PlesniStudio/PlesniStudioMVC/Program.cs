using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PlesniStudioBLL.Services;
using PlesniStudioDAL.Data;
using PlesniStudioDAL.Entities;
using PlesniStudioMVC.Controllers;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") 
?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<PlesniStudioDbContext>(options => options.UseSqlServer(connectionString));

builder.Services.AddIdentity<User, IdentityRole>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
    options.Password.RequireNonAlphanumeric = false;
})
    .AddEntityFrameworkStores<PlesniStudioDbContext>()
    .AddErrorDescriber<SrpskiIdentityErrorDescriber>()
    .AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Nalog/Dobrodosli";
    options.AccessDeniedPath = "/Nalog/Dobrodosli";
});

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddScoped<PlesniStilService>();
builder.Services.AddScoped<GrupaService>();
builder.Services.AddScoped<TreningService>();
builder.Services.AddScoped<PrijavaNaTreningService>();
builder.Services.AddScoped<ClanarinaService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

await DbSeeder.SeedAsync(app.Services);
app.Run();
