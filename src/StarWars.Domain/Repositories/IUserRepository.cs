using StarWars.Domain.Entities;

namespace StarWars.Domain.Repositories;

public interface IUserRepository : IRepository<User>
{
    Task<User?> FindByUsernameAsync(string username);
}
