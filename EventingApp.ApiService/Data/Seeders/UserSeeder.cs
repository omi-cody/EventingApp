using EventingApp.ApiService.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace EventingApp.ApiService.Data.Seeders;

public static class UserSeeder
{
    public static async Task SeedAsync(DbContext context, CancellationToken cancellationToken)
    {
        // Define users to seed
        var usersToSeed = new List<User>
        {
            new()
            {
                Id = Guid.Parse("11111111-1111-1111-1111-111111111111"), Name = "Alice Smith",
                Email = "alice@example.com", Address = "123 Main St"
            },
            new()
            {
                Id = Guid.Parse("22222222-2222-2222-2222-222222222222"), Name = "Bob Johnson",
                Email = "bob@example.com", Address = "456 Elm St"
            },
            new()
            {
                Id = Guid.Parse("33333333-3333-3333-3333-333333333333"), Name = "Carol Lee",
                Email = "carol@example.com", Address = "789 Oak Ave"
            },
            new()
            {
                Id = Guid.Parse("44444444-4444-4444-4444-444444444444"), Name = "David King",
                Email = "david@example.com", Address = "321 Pine Rd"
            },
            new()
            {
                Id = Guid.Parse("55555555-5555-5555-5555-555555555555"), Name = "Eve Martin", Email = "eve@example.com",
                Address = "654 Maple St"
            }
        };

        // Get IDs of existing users to avoid duplication
        var existingUserIds = await context.Set<User>()
            .Where(u => usersToSeed.Select(x => x.Id).Contains(u.Id)) //(x =>new { x.Id,x.Name}) for multiple columns
            .Select(u => u.Id)
            .ToListAsync(cancellationToken);

        // Filter users that are not already in database
        var newUsers = usersToSeed.ExceptBy(existingUserIds, x => x.Id).ToArray();
        
        // context.Set<User>().AddRange(newUsers);
        // await context.SaveChangesAsync(cancellationToken); automatically checks the empty array

        if (newUsers.Length > 0)
        {
            await context.Set<User>().AddRangeAsync(newUsers, cancellationToken);
            await context.SaveChangesAsync(cancellationToken);
        }
    }
    
}