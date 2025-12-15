using Microsoft.AspNetCore.Identity;
using System.Threading.Tasks;

namespace TalentoPlus.Web.Data;

// Static class to ensure the creation of the administrator user and initial roles.
public static class IdentityDataSeeder
{
    private const string AdminRole = "Administrator";
    private const string AdminEmail = "admin@talentoplus.com";
    private const string AdminPassword = "Admin123!"; // Credential defined in the README

    public static async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager)
    {
        if (!await roleManager.RoleExistsAsync(AdminRole))
        {
            await roleManager.CreateAsync(new IdentityRole(AdminRole));
        }
    }

    public static async Task SeedAdminUserAsync(UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager)
    {
        // 1. Create the Administrator user if it does not exist
        var adminUser = await userManager.FindByEmailAsync(AdminEmail);

        if (adminUser == null)
        {
            adminUser = new IdentityUser
            {
                UserName = AdminEmail,
                Email = AdminEmail,
                EmailConfirmed = true // Confirmed for immediate login
            };

            // Error Handling: We use try-catch for the user creation operation
            var result = await userManager.CreateAsync(adminUser, AdminPassword);
            
            if (result.Succeeded)
            {
                // 2. Assign the Administrator role
                await userManager.AddToRoleAsync(adminUser, AdminRole);
                Console.WriteLine("[INFO] Default Administrator user created.");
            }
            else
            {
                // Error: Password does not meet requirements, etc.
                Console.WriteLine($"[FATAL ERROR] Failed to create Admin user: {string.Join(", ", result.Errors.Select(e => e.Description))}");
            }
        }
    }
}