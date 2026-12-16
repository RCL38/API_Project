using Microsoft.EntityFrameworkCore.Storage;
using Repository;

namespace webAPI.Tests.Integration;

public abstract class IntegrationTestBase : IDisposable
{
    protected readonly storeDBContext _context;
    private readonly IDbContextTransaction _transaction;

    protected IntegrationTestBase(DatabaseFixture fixture)
    {
        _context = fixture.CreateContext();
        _transaction = _context.Database.BeginTransaction();
    }

    protected async Task SaveSeedAsync(params object[] entities)
    {
        _context.AddRange(entities);
        await _context.SaveChangesAsync();
        _context.ChangeTracker.Clear();
    }

    public void Dispose()
    {
        _transaction.Dispose();
        _context.Dispose();
    }
}
