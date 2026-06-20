using AlMahmoud.Data;
using Microsoft.EntityFrameworkCore;

namespace AlMahmoud.Tests.Helpers;

/// <summary>
/// Builds an isolated in-memory <see cref="IDbContextFactory{TContext}"/> per test.
/// Pass the same <c>dbName</c> to <see cref="NewContext"/> for re-opening.
/// </summary>
internal static class TestDbContextFactory
{
    public static string NewDbName() => $"AlMahmoud.Tests-{Guid.NewGuid():N}";

    public static IDbContextFactory<AppDbContext> Create(string dbName)
        => new InMemoryFactory(BuildOptions(dbName));

    public static AppDbContext NewContext(string dbName)
        => new(BuildOptions(dbName));

    private static DbContextOptions<AppDbContext> BuildOptions(string dbName) =>
        new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(dbName)
            .ConfigureWarnings(w => w.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.InMemoryEventId.TransactionIgnoredWarning))
            .Options;

    private sealed class InMemoryFactory(DbContextOptions<AppDbContext> options) : IDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext() => new(options);

        public Task<AppDbContext> CreateDbContextAsync(CancellationToken cancellationToken = default)
            => Task.FromResult(new AppDbContext(options));
    }
}