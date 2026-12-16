using Microsoft.EntityFrameworkCore;
using Repository;

namespace webAPI.Tests.Integration;

public class DatabaseFixture : IDisposable
{
    // A separate test database: never storeDB
    private const string ConnectionString =
        @"Server=localhost\SQLEXPRESS;Database=storeDB_Tests;Trusted_Connection=True;TrustServerCertificate=True";

    public DatabaseFixture()
    {
        using var context = CreateContext();
        context.Database.EnsureDeleted();
        context.Database.EnsureCreated();
    }

    public storeDBContext CreateContext() =>
        new(new DbContextOptionsBuilder<storeDBContext>().UseSqlServer(ConnectionString).Options);

    public void Dispose()
    {
        using var context = CreateContext();
        context.Database.EnsureDeleted();
    }
}

[CollectionDefinition(Name)]
public class DatabaseCollection : ICollectionFixture<DatabaseFixture>
{
    public const string Name = "Database";
}
