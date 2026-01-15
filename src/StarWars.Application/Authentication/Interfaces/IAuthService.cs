using StarWars.Application.Authentication.DTOs;

namespace StarWars.Application.Authentication.Interfaces;

public interface IAuthService
{
    Task<AuthResultDto> LoginAsync(string username, string password);
}
