using Microsoft.AspNetCore.Identity;
using SmartHome.Infrastructure;
using SmartHome.Infrastructure.Models;

namespace SmartHome.Identity.REST.Security;

public static class IdentityBootstrap
{
    public static async Task InitializeAsync(IServiceProvider services, IConfiguration configuration)
    {
        var roles = services.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var role in Lab5Roles.All)
        {
            if (!await roles.RoleExistsAsync(role))
            {
                EnsureSucceeded(await roles.CreateAsync(new IdentityRole(role)));
            }
        }

        var email = configuration["BootstrapAdmin:Email"];
        var password = configuration["BootstrapAdmin:Password"];
        if (string.IsNullOrWhiteSpace(email) && string.IsNullOrWhiteSpace(password))
        {
            return;
        }
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            throw new InvalidOperationException("Set both BootstrapAdmin:Email and BootstrapAdmin:Password.");
        }

        var users = services.GetRequiredService<UserManager<ApplicationUser>>();
        var existing = await users.FindByEmailAsync(email);
        if (existing is not null)
        {
            if (!await users.IsInRoleAsync(existing, Lab5Roles.Administrator))
            {
                throw new InvalidOperationException("Choose a bootstrap email that is not registered yet.");
            }
            return;
        }

        var context = services.GetRequiredService<SmartHomeContext>();
        await using var transaction = await context.Database.BeginTransactionAsync();
        var administrator = new ApplicationUser
        {
            UserName = email,
            Email = email,
            DisplayName = "SmartHome Administrator"
        };
        EnsureSucceeded(await users.CreateAsync(administrator, password));
        EnsureSucceeded(await users.AddToRoleAsync(administrator, Lab5Roles.Administrator));
        await transaction.CommitAsync();
    }

    private static void EnsureSucceeded(IdentityResult result)
    {
        if (!result.Succeeded)
        {
            throw new InvalidOperationException(
                "Identity initialization failed: " + string.Join(", ", result.Errors.Select(error => error.Code)));
        }
    }
}
