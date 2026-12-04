using Microsoft.AspNetCore.Identity;

namespace GestaoEmpregados.Data;

public static class IdentitySeed
{
    public const string AdministratorRole = "Admin";

    public static async Task InitializeAsync(IServiceProvider services, IConfiguration configuration)
    {
        using var scope = services.CreateScope();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger(nameof(IdentitySeed));

        if (!await roleManager.RoleExistsAsync(AdministratorRole))
        {
            var roleResult = await roleManager.CreateAsync(new IdentityRole(AdministratorRole));
            if (!roleResult.Succeeded)
            {
                throw new InvalidOperationException(
                    $"Não foi possível criar a função de administrador: {string.Join("; ", roleResult.Errors.Select(error => error.Description))}");
            }
        }

        var adminEmail = configuration["Admin:Email"];
        if (string.IsNullOrWhiteSpace(adminEmail))
        {
            return;
        }

        var adminUser = await userManager.FindByEmailAsync(adminEmail);
        if (adminUser is null)
        {
            var adminPassword = configuration["Admin:Password"];
            if (string.IsNullOrWhiteSpace(adminPassword))
            {
                logger.LogWarning("A conta configurada em Admin:Email ainda não existe.");
                return;
            }

            adminUser = new IdentityUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true
            };

            var createResult = await userManager.CreateAsync(adminUser, adminPassword);
            if (!createResult.Succeeded)
            {
                throw new InvalidOperationException(
                    $"Não foi possível criar a conta administradora: {string.Join("; ", createResult.Errors.Select(error => error.Description))}");
            }
        }

        if (!await userManager.IsInRoleAsync(adminUser, AdministratorRole))
        {
            var result = await userManager.AddToRoleAsync(adminUser, AdministratorRole);
            if (!result.Succeeded)
            {
                throw new InvalidOperationException(
                    $"Não foi possível atribuir a função de administrador: {string.Join("; ", result.Errors.Select(error => error.Description))}");
            }
        }
    }
}
