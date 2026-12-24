using Microsoft.AspNetCore.Identity;

namespace AlMahmoud.Web.Features.Admin;

public static class SeedAdmin
{
    public const string AdminRole = "Admin";

    public static async Task RunAsync(IServiceProvider services)
    {
        var userManager = services.GetRequiredService<UserManager<IdentityUser>>();
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var configuration = services.GetRequiredService<IConfiguration>();

        if (!await roleManager.RoleExistsAsync(AdminRole))
            await roleManager.CreateAsync(new IdentityRole(AdminRole));

        var email = configuration["Admin:Email"] ?? "admin@almahmoud.local";
        var password = configuration["Admin:Password"];

        var user = await userManager.FindByEmailAsync(email);
        if (user is null)
        {
            // No built-in default: a published default password would open the admin area.
            if (string.IsNullOrWhiteSpace(password))
                return;

            user = new IdentityUser { UserName = email, Email = email, EmailConfirmed = true };
            var result = await userManager.CreateAsync(user, password);
            if (!result.Succeeded)
                return;
        }

        if (!await userManager.IsInRoleAsync(user, AdminRole))
            await userManager.AddToRoleAsync(user, AdminRole);
    }
}
