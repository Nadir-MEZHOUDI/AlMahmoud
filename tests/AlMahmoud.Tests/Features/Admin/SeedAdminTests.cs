using AlMahmoud.Data;
using AlMahmoud.Web.Features.Admin;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace AlMahmoud.Tests.Features.Admin;

public class SeedAdminTests
{
    [Fact]
    public async Task RunAsync_CreatesAdminRoleAndUser()
    {
        var (provider, dbName) = BuildProvider(("Admin:Email", "admin@x.com"), ("Admin:Password", "P@ssw0rd!"));

        using (var scope = provider.CreateScope())
            await SeedAdmin.RunAsync(scope.ServiceProvider);

        using var verifyScope = provider.CreateScope();
        var verify = verifyScope.ServiceProvider.GetRequiredService<AppDbContext>();
        Assert.True(await verify.Roles.AnyAsync(r => r.Name == "Admin"));
        Assert.True(await verify.Users.AnyAsync(u => u.Email == "admin@x.com"));

        var userManager = verifyScope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
        var admin = await userManager.FindByEmailAsync("admin@x.com");
        Assert.NotNull(admin);
        Assert.True(await userManager.IsInRoleAsync(admin!, "Admin"));
    }

    [Fact]
    public async Task RunAsync_DoesNotDuplicate_WhenCalledTwice()
    {
        var (provider, _) = BuildProvider(("Admin:Password", "P@ssw0rd!"));

        using (var scope = provider.CreateScope())
            await SeedAdmin.RunAsync(scope.ServiceProvider);
        using (var scope = provider.CreateScope())
            await SeedAdmin.RunAsync(scope.ServiceProvider);

        using var verifyScope = provider.CreateScope();
        var verify = verifyScope.ServiceProvider.GetRequiredService<AppDbContext>();
        Assert.Equal(1, await verify.Roles.CountAsync(r => r.Name == "Admin"));
        Assert.Equal(1, await verify.Users.CountAsync());
    }

    [Fact]
    public async Task RunAsync_CreatesNoUser_WhenPasswordIsNotConfigured()
    {
        var (provider, _) = BuildProvider();

        using (var scope = provider.CreateScope())
            await SeedAdmin.RunAsync(scope.ServiceProvider);

        using var verifyScope = provider.CreateScope();
        Assert.False(await verifyScope.ServiceProvider.GetRequiredService<AppDbContext>().Users.AnyAsync());
    }

    private static (IServiceProvider provider, string dbName) BuildProvider(params (string key, string value)[] configEntries)
    {
        var dbName = $"SeedAdminTests-{Guid.NewGuid():N}";

        var configBuilder = new ConfigurationBuilder();
        foreach (var (key, value) in configEntries)
            configBuilder.AddInMemoryCollection(new Dictionary<string, string?> { [key] = value });
        var configuration = configBuilder.Build();

        var services = new ServiceCollection();
        services.AddSingleton<IConfiguration>(configuration);
        services.AddLogging(b => b.AddProvider(NullLoggerProvider.Instance));

        services.AddDbContext<AppDbContext>(o =>
            o.UseInMemoryDatabase(dbName)
             .ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning)));

        services.AddIdentityCore<IdentityUser>()
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<AppDbContext>()
            .AddSignInManager();

        return (services.BuildServiceProvider(validateScopes: false), dbName);
    }
}