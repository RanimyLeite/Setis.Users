using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Setis.Users.Domain.Entities;
using Setis.Users.Infrastructure.Data;

namespace Setis.Users.Infrastructure.Seed;

/// <summary>
/// Seed opcional de usuários para ambiente de desenvolvimento.
/// </summary>
public static class DataSeeder
{
    public static async Task SeedAsync(UsersDbContext context, ILogger logger, CancellationToken cancellationToken = default)
    {
        if (await context.Users.AnyAsync(cancellationToken))
            return;

        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        var users = new List<User>
        {
            new()
            {
                Name = "Alice Silva",
                Email = "alice@example.com",
                BirthDate = new DateOnly(1990, 5, 15),
                CreatedAt = today,
                UpdatedAt = today
            },
            new()
            {
                Name = "Bruno Costa",
                Email = "bruno@example.com",
                BirthDate = new DateOnly(1985, 11, 20),
                CreatedAt = today,
                UpdatedAt = today
            }
        };

        await context.Users.AddRangeAsync(users, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Database seeded with {Count} users.", users.Count);
    }
}
