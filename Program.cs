using Microsoft.EntityFrameworkCore;
using PakistanTourPlanner.Data;
using PakistanTourPlanner.Models;
using PakistanTourPlanner.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
var dbPath = Path.Combine(builder.Environment.ContentRootPath, "tour.db");
builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseSqlite($"Data Source={dbPath}"));
builder.Services.AddSingleton<AiWeatherService>();
builder.Services.AddHttpClient();

var app = builder.Build();

// Seed database on startup — drop & recreate if schema is incomplete
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    // If any expected table is missing, wipe and start fresh
    bool schemaOk = true;
    try { db.Set<MonthlyWeather>().Any(); }
    catch { schemaOk = false; }

    if (!schemaOk)
    {
        db.Database.EnsureDeleted();
    }

    db.Database.EnsureCreated();

    if (!db.Locations.Any())
    {
        db.Locations.AddRange(SeedData.GetLocations());
        db.SaveChanges();
        db.LocationImages.AddRange(ImageSeedData.GetImages());
        db.SaveChanges();
        db.Set<MonthlyWeather>().AddRange(MonthlyWeatherSeedData.GetWeatherData());
        db.SaveChanges();
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseRouting();
app.UseAuthorization();
app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

var port = Environment.GetEnvironmentVariable("PORT") ?? "5074";
app.Run($"http://0.0.0.0:{port}");
