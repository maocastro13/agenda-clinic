using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace AgendaClinic.Infrastructure.Persistence;

/// <summary>Lets the EF Core tools create the context (migrations) against LocalDB.</summary>
public sealed class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<AgendaDbContext>
{
    private const string ConnectionString =
        @"Server=(localdb)\MSSQLLocalDB;Database=AgendaClinic;Trusted_Connection=True;TrustServerCertificate=True";

    /// <inheritdoc />
    public AgendaDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<AgendaDbContext>().UseSqlServer(ConnectionString).Options;
        return new AgendaDbContext(options);
    }
}
