using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Setis.Users.Infrastructure.Data;

/// <summary>
/// Factory utilizada pelo EF Core Tools em design-time (migrations).
/// </summary>
public class UsersDbContextFactory : IDesignTimeDbContextFactory<UsersDbContext>
{
    public UsersDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<UsersDbContext>();
        optionsBuilder.UseNpgsql(
            "Host=localhost;Port=5432;Database=setis_users_db;Username=postgres;Password=postgres");

        return new UsersDbContext(optionsBuilder.Options);
    }
}
