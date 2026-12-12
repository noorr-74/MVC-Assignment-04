using EcommerceMvc.BLL;
using EcommerceMvc.DAL;
using EcommerceMvc.DAL.Data;
using EcommerceMvc.PL.Utilities;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services
    .AddDataAccess(builder.Configuration.GetConnectionString("Default") ?? "Data Source=ecommerce-mvc.db")
    .AddBusinessLogic();

builder.Services.AddScoped<IImageStorage, ImageStorage>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();
    await DbSeeder.SeedAsync(db);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

// Friendly pages for 404 and other empty error responses (e.g. /Products/Details/999)
app.UseStatusCodePagesWithReExecute("/Home/StatusCode", "?code={0}");

app.UseRouting();
app.UseAuthorization();
app.MapStaticAssets();

app.MapControllerRoute(
        name: "default",
        pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();

public partial class Program;
