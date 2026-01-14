using Microsoft.EntityFrameworkCore;
using StarWars.Domain.Entities;
using StarWars.Domain.Repositories;
using StarWars.Infrastructure.Data;

namespace StarWars.Infrastructure.Data.Repositories;

public class OtpRepository : Repository<Otp>, IOtpRepository
{
    public OtpRepository(StarWarsDbContext context) : base(context)
    {
    }

    public async Task<Otp?> FindValidOtpByEmailAsync(string email, string code)
    {
        return await _dbSet
            .Include(o => o.User)
            .Where(o => o.User.Email == email 
                && o.Code == code 
                && !o.IsUsed 
                && o.ExpiresAt > DateTime.UtcNow)
            .OrderByDescending(o => o.CreatedAt)
            .FirstOrDefaultAsync();
    }

    public async Task MarkAsUsedAsync(Guid otpId)
    {
        var otp = await GetByIdAsync(otpId);
        if (otp != null)
        {
            otp.IsUsed = true;
            await UpdateAsync(otp);
            await SaveChangesAsync();
        }
    }

    public async Task CleanupExpiredOtpsAsync()
    {
        var expiredOtps = await _dbSet
            .Where(o => o.ExpiresAt < DateTime.UtcNow || o.IsUsed)
            .ToListAsync();

        foreach (var otp in expiredOtps)
        {
            await DeleteAsync(otp);
        }

        await SaveChangesAsync();
    }
}
