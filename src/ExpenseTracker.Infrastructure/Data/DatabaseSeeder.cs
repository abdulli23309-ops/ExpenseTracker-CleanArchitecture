using ExpenseTracker.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.Infrastructure.Data;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(ApplicationDbContext context)
    {
        if (!context.Users.Any())
        {
            var demoUser = new User(
                Guid.Parse("11111111-1111-1111-1111-111111111111"),
                "Demo User",
                "demo@expensetracker.com",
                "hashed_password_placeholder"
            );

            context.Users.Add(demoUser);
            await context.SaveChangesAsync();
        }
    }
}