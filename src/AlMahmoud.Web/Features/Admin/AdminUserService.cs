using Microsoft.AspNetCore.Identity;

namespace AlMahmoud.Web.Features.Admin;

public class AdminUserService(UserManager<IdentityUser> userManager)
{
    public async Task<IReadOnlyList<UserDto>> ListAsync()
    {
        var admins = await userManager.GetUsersInRoleAsync(SeedAdmin.AdminRole);
        var adminIds = admins.Select(u => u.Id).ToHashSet();

        var all = userManager.Users.OrderBy(u => u.Email).ToList();
        return all
            .Select(u => new UserDto(
                u.Id,
                u.Email ?? u.UserName ?? "—",
                adminIds.Contains(u.Id),
                u.EmailConfirmed,
                u.LockoutEnd?.DateTime > DateTime.UtcNow))
            .ToList();
    }

    public async Task<(bool Ok, string? Error)> CreateAsync(string email, string password, bool isAdmin)
    {
        email = email.Trim();
        if (await userManager.FindByEmailAsync(email) is not null)
            return (false, "المستخدم موجود مسبقًا.");

        var user = new IdentityUser { UserName = email, Email = email, EmailConfirmed = true };
        var result = await userManager.CreateAsync(user, password);
        if (!result.Succeeded)
            return (false, string.Join("؛ ", result.Errors.Select(e => e.Description)));

        if (isAdmin)
            await userManager.AddToRoleAsync(user, SeedAdmin.AdminRole);
        return (true, null);
    }

    public async Task<(bool Ok, string? Error)> ResetPasswordAsync(string id, string newPassword)
    {
        var user = await userManager.FindByIdAsync(id);
        if (user is null) return (false, "المستخدم غير موجود.");

        var token = await userManager.GeneratePasswordResetTokenAsync(user);
        var result = await userManager.ResetPasswordAsync(user, token, newPassword);
        return result.Succeeded
            ? (true, null)
            : (false, string.Join("؛ ", result.Errors.Select(e => e.Description)));
    }

    public async Task ToggleAdminAsync(string id)
    {
        var user = await userManager.FindByIdAsync(id);
        if (user is null) return;

        if (await userManager.IsInRoleAsync(user, SeedAdmin.AdminRole))
        {
            // Guard: never demote the last admin.
            var admins = await userManager.GetUsersInRoleAsync(SeedAdmin.AdminRole);
            if (admins.Count <= 1) return;
            await userManager.RemoveFromRoleAsync(user, SeedAdmin.AdminRole);
        }
        else
        {
            await userManager.AddToRoleAsync(user, SeedAdmin.AdminRole);
        }
    }

    public async Task<(bool Ok, string? Error)> DeleteAsync(string id)
    {
        var user = await userManager.FindByIdAsync(id);
        if (user is null) return (false, "المستخدم غير موجود.");

        // Guard: never delete the last admin.
        if (await userManager.IsInRoleAsync(user, SeedAdmin.AdminRole))
        {
            var admins = await userManager.GetUsersInRoleAsync(SeedAdmin.AdminRole);
            if (admins.Count <= 1) return (false, "لا يمكن حذف آخر مدير.");
        }
        await userManager.DeleteAsync(user);
        return (true, null);
    }
}

public record UserDto(string Id, string Email, bool IsAdmin, bool EmailConfirmed, bool IsLocked);