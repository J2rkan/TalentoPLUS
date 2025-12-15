using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.EntityFrameworkCore;
using TalentoPlus.Infrastructure.Persistence;
using TalentoPlus.API;
using Microsoft.AspNetCore.Identity;
using TalentoPlus.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Configuración de CORS para permitir que la Web App acceda a la API
builder.Services.AddCors(options =>
{
    options.AddPolicy("CorsPolicy",
        builder => builder.AllowAnyOrigin() // Permitir cualquier origen (ej: Web App)
                          .AllowAnyMethod()
                          .AllowAnyHeader());
});

// 1. Configuración de la Base de Datos (PostgreSQL)
// La cadena de conexión se leerá de la configuración (appsettings.json o variables de entorno)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"),
        b => b.MigrationsAssembly("TalentoPlus.Infrastructure"))); // Importante para las migraciones

// 2. Configuración de ASP.NET Core Identity (Para el Administrador)
builder.Services.AddIdentity<IdentityUser, IdentityRole>()
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();

// 3. Configuración de Servicios de Clean Architecture
builder.Services.AddCoreServices(builder.Configuration); // Extensión que acabamos de crear

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configuración del Pipeline HTTP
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
app.UseRouting(); // Importante para que CORS funcione

app.UseCors("CorsPolicy"); // Usar la política de CORS definida

app.UseAuthorization();

app.MapControllers();

// 4. Aplicar Migraciones al iniciar la aplicación (Opcional en Prod, pero útil en Dev)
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