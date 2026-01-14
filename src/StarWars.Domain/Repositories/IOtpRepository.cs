using StarWars.Domain.Entities;

namespace StarWars.Domain.Repositories;

public interface IOtpRepository : IRepository<Otp>
{
    Task<Otp?> FindValidOtpByEmailAsync(string email, string code);
    Task MarkAsUsedAsync(Guid otpId);
    Task CleanupExpiredOtpsAsync();
}
