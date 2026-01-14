namespace StarWars.Domain.Services;

public interface IOtpValidator
{
    bool IsValid(string code, DateTime expiresAt, bool isUsed);
}
