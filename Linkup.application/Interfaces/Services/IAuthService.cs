using Linkup.domain.Entities;

namespace Linkup.application.Interfaces.Services;

public interface IAuthService
{
    public string PasswordHash(string plainPassword);
    public bool VerifyPassword(string plainPassword, string hashedPassword);

    Task SendEmailVerfication(string userId,string userEmail);

    Task VerifyToken(VerificationToken token);
}