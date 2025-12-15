using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using TalentoPlus.Infrastructure.Persistence;
using TalentoPlus.Web.Extensions; // To register Clean Architecture services
using TalentoPlus.Web.Data; // For Identity services and Seed Data
using System;

var builder = WebApplication.CreateBuilder(args);

// 1. Database Configuration (PostgreSQL)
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

// 3. Service Configuration (MVC/Razor Pages and Clean Architecture Classes)
builder.Services.AddRazorPages();
builder.Services.AddControllersWithViews(); // If MVC is used for parts
builder.Services.AddCoreServices(builder.Configuration); // Extension for Repositories, Handlers, etc.

var app = builder.Build();

// HTTP Pipeline Configuration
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

// Authentication and Authorization are crucial for the Admin module
app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// 4. Apply Migrations and Create Initial Admin User
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<AppDbContext>();
    var userManager = services.GetRequiredService<UserManager<IdentityUser>>();
    var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

    try
    {
        // Apply Migrations
        context.Database.Migrate();

        // Initialize data (Seed Data)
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