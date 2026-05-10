using GLMS.Domain.Services;
using GLMS.Domain.Services.Patterns;
using Microsoft.EntityFrameworkCore;
using Part2.GLMS.Monolith.Data;
using Part2.GLMS.Monolith.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<MonolithDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddGlmsDomainServices();
builder.Services.AddScoped<MonolithFileStorageService>();
builder.Services.AddHttpClient<MonolithCurrencyRateProvider>((sp, client) =>
{
    var baseUrl = sp.GetRequiredService<IConfiguration>()["CurrencyApi:BaseUrl"] ?? "https://open.er-api.com/v6/latest/";
    client.BaseAddress = new Uri(baseUrl);
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<MonolithDbContext>();
    var pendingMigrations = await db.Database.GetPendingMigrationsAsync();
    if (pendingMigrations.Any())
    {
        await db.Database.MigrateAsync();
    }
    else
    {
        await db.Database.EnsureCreatedAsync();
    }
    await MonolithDataSeeder.SeedAsync(db);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();
app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}");
app.Run();
