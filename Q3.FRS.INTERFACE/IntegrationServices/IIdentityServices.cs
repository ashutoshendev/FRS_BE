using Q3.FRS.DOMAIN.Entities;

namespace Q3.FRS.INTERFACE.IntegrationServices;

public interface IJwtTokenGenerator
{
    string GenerateToken(User user, IReadOnlyList<string> roles, DateTime expiresOnUtc);
}

public interface IPasswordHasher
{
    string HashPassword(string password);

    bool VerifyPassword(string password, string hash);
}
