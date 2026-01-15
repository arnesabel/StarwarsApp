using Microsoft.EntityFrameworkCore;
using StarWars.Domain.Entities;
using StarWars.Infrastructure.Data;
using StarWars.Application.Authentication.Interfaces;

namespace StarWars.Infrastructure.Authentication.Services;

public class DatabaseSeeder
{
    private readonly StarWarsDbContext _context;
    private readonly IPasswordHasher _passwordHasher;

    public DatabaseSeeder(StarWarsDbContext context, IPasswordHasher passwordHasher)
    {
        _context = context;
        _passwordHasher = passwordHasher;
    }

    public async Task SeedAsync()
    {
        // Ensure database is created
        await _context.Database.EnsureCreatedAsync();

        // Check if users already exist
        if (await _context.Users.AnyAsync())
        {
            return; // Already seeded
        }

        // Seed default user
        var defaultUser = new User
        {
            Id = Guid.NewGuid(),
            Username = "admin",
            PasswordHash = _passwordHasher.HashPassword("admin123"),
            CreatedAt = DateTime.UtcNow,
            IsActive = true
        };

        await _context.Users.AddAsync(defaultUser);
        await _context.SaveChangesAsync();
    }
}
