using GECO.Infrastructure.Data;
using GECO.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Serilog;

WebApplicationBuilder constructor = WebApplication.CreateBuilder(args);

Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(constructor.Configuration)
    .CreateLogger();

constructor.Host.UseSerilog();

string cadenaConexion = constructor.Configuration.GetConnectionString("GecoConexion")
    ?? throw new InvalidOperationException("No se encontró la cadena de conexión GecoConexion.");

constructor.Services.AddDbContext<GecoDbContext>(opciones =>
{
    opciones.UseSqlServer(cadenaConexion);
});

constructor.Services.AddDefaultIdentity<UsuarioAplicacion>(opciones =>
{
    opciones.SignIn.RequireConfirmedAccount = false;

    opciones.Password.RequiredLength = 8;
    opciones.Password.RequireDigit = true;
    opciones.Password.RequireLowercase = true;
    opciones.Password.RequireUppercase = true;
    opciones.Password.RequireNonAlphanumeric = false;

    opciones.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(10);
    opciones.Lockout.MaxFailedAccessAttempts = 5;
    opciones.Lockout.AllowedForNewUsers = true;

    opciones.User.RequireUniqueEmail = true;
})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<GecoDbContext>()
.AddDefaultTokenProviders();

constructor.Services.ConfigureApplicationCookie(opciones =>
{
    opciones.LoginPath = "/Identity/Account/Login";
    opciones.LogoutPath = "/Identity/Account/Logout";
    opciones.AccessDeniedPath = "/Identity/Account/AccessDenied";
    opciones.Cookie.HttpOnly = true;
    opciones.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    opciones.Cookie.SameSite = SameSiteMode.Lax;
    opciones.SlidingExpiration = true;
    opciones.ExpireTimeSpan = TimeSpan.FromHours(8);
});

constructor.Services.AddControllersWithViews(opciones =>
{
    opciones.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
});

constructor.Services.AddRazorPages();

WebApplication aplicacion = constructor.Build();

if (!aplicacion.Environment.IsDevelopment())
{
    aplicacion.UseExceptionHandler("/Home/Error");
    aplicacion.UseHsts();
}

aplicacion.UseHttpsRedirection();
aplicacion.UseStaticFiles();

aplicacion.UseRouting();

aplicacion.UseAuthentication();
aplicacion.UseAuthorization();

aplicacion.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

aplicacion.MapRazorPages();

aplicacion.Run();