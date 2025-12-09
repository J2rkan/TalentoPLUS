namespace TalentoPlus.Web.Extensions;

public class IdentityDataSeeder
{
    using Microsoft.AspNetCore.Identity;
using System.Threading.Tasks;

namespace TalentoPlus.Web.Data
{
    // Clase estática para asegurar la creación del usuario administrador y los roles iniciales.
    public static class IdentityDataSeeder
    {
        private const string AdminRole = "Administrator";
        private const string AdminEmail = "admin@talentoplus.com";
        private const string AdminPassword = "Admin123!"; // Credencial definida en el README

        public static async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager)
        {
            if (!await roleManager.RoleExistsAsync(AdminRole))
            {
                await roleManager.CreateAsync(new IdentityRole(AdminRole));
            }
        }

        public static async Task SeedAdminUserAsync(UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            // 1. Crear el usuario Administrador si no existe
            var adminUser = await userManager.FindByEmailAsync(AdminEmail);

            if (adminUser == null)
            {
                adminUser = new IdentityUser
                {
                    UserName = AdminEmail,
                    Email = AdminEmail,
                    EmailConfirmed = true // Confirmado para login inmediato
                };

                // Manejo de Error: Usamos try-catch para la operación de creación de usuario
                var result = await userManager.CreateAsync(adminUser, AdminPassword);
                
                if (result.Succeeded)
                {
                    // 2. Asignar el rol de Administrador
                    await userManager.AddToRoleAsync(adminUser, AdminRole);
                    Console.WriteLine("[INFO] Default Administrator user created.");
                }
                else
                {
                    // Error: La contraseña no cumple con los requisitos, etc.
                    Console.WriteLine($"[FATAL ERROR] Failed to create Admin user: {string.Join(", ", result.Errors.Select(e => e.Description))}");
                }
            }
        }
    }
}
}