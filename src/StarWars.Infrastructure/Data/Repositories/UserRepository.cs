using Microsoft.EntityFrameworkCore;
using StarWars.Domain.Entities;
using StarWars.Domain.Repositories;
using StarWars.Infrastructure.Data;

namespace StarWars.Infrastructure.Data.Repositories;

public class UserRepository : Repository<User>, IUserRepository
{
    public UserRepository(StarWarsDbContext context) : base(context)
    {
    }

    public async Task<User?> FindByEmailAsync(string email)
    {
        return await _dbSet
            .FirstOrDefaultAsync(u => u.Email == email);
    }

    public async Task<User> FindOrCreateByEmailAsync(string email)
    {
        var user = await FindByEmailAsync(email);
        
        if (user == null)
        {
            user = new User
            {
                Id = Guid.NewGuid(),
                Email = email,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };
            await AddAsync(user);
            await SaveChangesAsync();
        }
        
        return user;
    }
}
