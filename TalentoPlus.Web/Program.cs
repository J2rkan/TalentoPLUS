using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using TalentoPlus.Infrastructure.Persistence;
using TalentoPlus.Web.Extensions; // Para registrar servicios de Clean Architecture
using TalentoPlus.Web.Data; // Para los servicios de Identity y Seed Data
using System;

var builder = WebApplication.CreateBuilder(args);

// 1. Configuración de la Base de Datos (PostgreSQL)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"),
        b => b.MigrationsAssembly("TalentoPlus.Infrastructure"))); 

builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
    {
        options.SignIn.RequireConfirmedAccount = false;
    })
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();

// Configure application cookie for login redirects
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.LogoutPath = "/Account/Logout";
    options.AccessDeniedPath = "/Account/AccessDenied";
});

// 3. Configuración de Servicios (MVC/Razor Pages y Clases de Clean Architecture)
builder.Services.AddRazorPages();
builder.Services.AddControllersWithViews(); // Si se usa MVC para partes
builder.Services.AddCoreServices(builder.Configuration); // Extensión para Repositorios, Handlers, etc.

var app = builder.Build();

// Configuración del Pipeline HTTP
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

// app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// Autenticación y Autorización son cruciales para el módulo del Admin
app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// 4. Aplicar Migraciones y Crear Usuario Administrador Inicial
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<AppDbContext>();
    var userManager = services.GetRequiredService<UserManager<IdentityUser>>();
    var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

    try
    {
        // Aplicar Migraciones
        context.Database.Migrate();

        // Inicializar datos (Seed Data)
        await IdentityDataSeeder.SeedRolesAsync(roleManager);
        await IdentityDataSeeder.SeedAdminUserAsync(userManager, roleManager);
        
        Console.WriteLine("[INFO] Database migrations and Identity seeding applied successfully.");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"[FATAL ERROR] Database setup failed: {ex.Message}");
    }
}

app.Run();