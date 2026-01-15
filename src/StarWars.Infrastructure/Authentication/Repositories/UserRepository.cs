using Microsoft.EntityFrameworkCore;
using StarWars.Domain.Entities;
using StarWars.Domain.Repositories;
using StarWars.Infrastructure.Data;
using StarWars.Infrastructure.Data.Repositories;

namespace StarWars.Infrastructure.Authentication.Repositories;

public class UserRepository : Repository<User>, IUserRepository
{
    public UserRepository(StarWarsDbContext context) : base(context)
    {
    }

    public async Task<User?> FindByUsernameAsync(string username)
    {
        return await _dbSet.FirstOrDefaultAsync(u => u.Username == username);
    }
}
