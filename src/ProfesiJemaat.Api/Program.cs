using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ProfesiJemaat.Api.Admin;
using ProfesiJemaat.Api.Data;
using ProfesiJemaat.Api.MasterList;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddDbContext<AppDbContext>((services, options) =>
    options.UseSqlite(services.GetRequiredService<IConfiguration>().GetConnectionString("Default")));
builder.Services.AddScoped<MasterListImporter>();
builder.Services.AddAdminAuthentication();

var app = builder.Build();

await using (var scope = app.Services.CreateAsyncScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();
    await AdminSeeder.SeedAsync(
        db,
        app.Configuration,
        scope.ServiceProvider.GetRequiredService<IPasswordHasher<AdminUser>>());
}

app.UseDefaultFiles();
app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapFallback("api/{**path}", () => Results.NotFound());
app.MapFallbackToFile("{*path:nonfile}", "index.html");

app.Run();

public partial class Program;
