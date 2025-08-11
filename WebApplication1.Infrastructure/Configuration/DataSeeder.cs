using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace WebApplication1.Infrastructure.Configuration;

public static class DataSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var roleMgr = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userMgr = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();

        const string adminRole = "Admin";
        if (!await roleMgr.RoleExistsAsync(adminRole))
        {
            await roleMgr.CreateAsync(new IdentityRole(adminRole));
        }

        var adminEmail = "admin@local.test";
        var user = await userMgr.FindByEmailAsync(adminEmail);
        if (user is null)
        {
            user = new IdentityUser { UserName = adminEmail, Email = adminEmail, EmailConfirmed = true };
            await userMgr.CreateAsync(user, "Admin@12345");
            await userMgr.AddToRoleAsync(user, adminRole);
        }
    }
}
