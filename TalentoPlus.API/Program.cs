using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.EntityFrameworkCore;
using TalentoPlus.Infrastructure.Persistence;
using TalentoPlus.API;
using Microsoft.AspNetCore.Identity;
using TalentoPlus.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// CORS configuration to allow Web App access to API
builder.Services.AddCors(options =>
{
    options.AddPolicy("CorsPolicy",
        builder => builder.AllowAnyOrigin() // Allow any origin (e.g., Web App)
                          .AllowAnyMethod()
                          .AllowAnyHeader());
});

// 1. Database Configuration (PostgreSQL)
// Connection string will be read from configuration (appsettings.json or environment variables)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"),
        b => b.MigrationsAssembly("TalentoPlus.Infrastructure"))); // Important for migrations

// 2. ASP.NET Core Identity Configuration (For Admin)
builder.Services.AddIdentity<IdentityUser, IdentityRole>()
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();

// 3. Clean Architecture Services Configuration
builder.Services.AddCoreServices(builder.Configuration); // Extension we just created

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// HTTP Pipeline Configuration
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c => 
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "TalentoPlus API V1");
        c.RoutePrefix = string.Empty;  // Set Swagger UI at the root
    });
}
// Ensure Swagger is always on for debugging if needed, but for now keep nicely inside Dev check or move out if issues persist.
// For this fix, let's just move it to root.

// app.UseHttpsRedirection();
app.UseRouting(); // Important for CORS to work

app.UseCors("CorsPolicy"); // Use defined CORS policy

app.UseAuthorization();

app.MapControllers();

// 4. Apply Migrations on app start (Optional in Prod, but useful in Dev)
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    try
    {
        context.Database.Migrate();
        Console.WriteLine("[INFO] Database migrations applied successfully.");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"[FATAL ERROR] Database migration failed: {ex.Message}");
    }
}

app.Run();