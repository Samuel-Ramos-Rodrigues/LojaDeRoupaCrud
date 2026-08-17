using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using LojaDeRoupaCrud.Areas.Identity.Data;
var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("LojaDeRoupaCrudContextConnection") ?? throw new InvalidOperationException("Connection string 'LojaDeRoupaCrudContextConnection' not found.");

builder.Services.AddDbContext<LojaDeRoupaCrudContext>(options => options.UseSqlServer(connectionString));

builder.Services.AddDefaultIdentity<Usuario>(options => options.SignIn.RequireConfirmedAccount = false).AddEntityFrameworkStores<LojaDeRoupaCrudContext>();

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();

app.UseAuthorization();

app.MapRazorPages();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();