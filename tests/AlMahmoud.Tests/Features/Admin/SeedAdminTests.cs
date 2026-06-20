using AlMahmoud.Data;
using AlMahmoud.Tests.Helpers;
using AlMahmoud.Web.Features.Admin;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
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

        await SeedAdmin.RunAsync(provider);

        await using var verify = TestDbContextFactory.NewContext(dbName);
        Assert.True(await verify.Roles.AnyAsync(r => r.Name == "Admin"));
        Assert.True(await verify.Users.AnyAsync(u => u.Email == "admin@x.com"));

        var userManager = provider.GetRequiredService<UserManager<IdentityUser>>();
        var admin = await userManager.FindByEmailAsync("admin@x.com");
        Assert.NotNull(admin);
        Assert.True(await userManager.IsInRoleAsync(admin!, "Admin"));
    }

    [Fact]
    public async Task RunAsync_DoesNotDuplicate_WhenCalledTwice()
    {
        var (provider, dbName) = BuildProvider();

        await SeedAdmin.RunAsync(provider);
        await SeedAdmin.RunAsync(provider);

        await using var verify = TestDbContextFactory.NewContext(dbName);
        Assert.Equal(1, await verify.Roles.CountAsync(r => r.Name == "Admin"));
        Assert.Equal(1, await verify.Users.CountAsync());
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

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(dbName)
            .Options;

        services.AddScoped(_ => new AppDbContext(options));

        services.AddIdentityCore<IdentityUser>()
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<AppDbContext>()
            .AddSignInManager();

        services.AddScoped<UserManager<IdentityUser>>();
        services.AddScoped<RoleManager<IdentityRole>>();

        return (services.BuildServiceProvider(validateScopes: true), dbName);
    }
}