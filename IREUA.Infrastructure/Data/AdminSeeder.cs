using IREUA.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace IREUA.Infrastructure.Data;

public static class AdminSeeder
{
    public static async Task SeedAdminAsync(UserManager<ApplicationUser> userManager)
    {
        const string email = "admin@ireua.ao";
        const string password = "Admin@2026!";

        var existingAdmin = await userManager.FindByEmailAsync(email);
        if (existingAdmin != null)
            return;

        var admin = new ApplicationUser
        {
            UserName = email,
            Email = email,
            NomeCompleto = "Administrador IREUA",
            EmailConfirmed = true
        };

        var result = await userManager.CreateAsync(admin, password);
        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            throw new Exception($"Erro ao criar admin: {errors}");
        }
    }
}
