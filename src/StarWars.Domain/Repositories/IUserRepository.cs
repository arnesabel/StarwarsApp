using StarWars.Domain.Entities;

namespace StarWars.Domain.Repositories;

public interface IUserRepository : IRepository<User>
{
    Task<User?> FindByEmailAsync(string email);
    Task<User> FindOrCreateByEmailAsync(string email);
}
