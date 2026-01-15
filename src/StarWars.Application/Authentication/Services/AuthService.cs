using StarWars.Application.Authentication.DTOs;
using StarWars.Application.Authentication.Interfaces;
using StarWars.Domain.Repositories;

namespace StarWars.Application.Authentication.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;

    public AuthService(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
    }

    public async Task<AuthResultDto> LoginAsync(string username, string password)
    {
        try
        {
            // Find user by username
            var user = await _userRepository.FindByUsernameAsync(username);

            if (user == null)
            {
                return new AuthResultDto
                {
                    Success = false,
                    Message = "Invalid username or password."
                };
            }

            // Verify password
            if (!_passwordHasher.VerifyPassword(password, user.PasswordHash))
            {
                return new AuthResultDto
                {
                    Success = false,
                    Message = "Invalid username or password."
                };
            }

            // Check if user is active
            if (!user.IsActive)
            {
                return new AuthResultDto
                {
                    Success = false,
                    Message = "User account is inactive."
                };
            }

            // Update last login
            user.LastLoginAt = DateTime.UtcNow;
            await _userRepository.UpdateAsync(user);
            await _userRepository.SaveChangesAsync();

            return new AuthResultDto
            {
                Success = true,
                Message = "Login successful.",
                UserId = user.Id,
                Username = user.Username
            };
        }
        catch (Exception ex)
        {
            return new AuthResultDto
            {
                Success = false,
                Message = $"Login failed: {ex.Message}"
            };
        }
    }
}
