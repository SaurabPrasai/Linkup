using Linkup.application.Interfaces.Repositories;
using Linkup.application.Interfaces.Services;
using Linkup.domain.Entities;
using MailKit.Net.Smtp;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using MimeKit;

namespace Linkup.application.Services;

public class AuthService:IAuthService
{
    private readonly string _smtpHost;
    private readonly int _smtpPort = 587;
    private readonly string _smtpUser;
    private readonly string _smtpKey;    
    private readonly IAuthRepository _authRepository;
    private readonly IConfiguration _configuration;
    public AuthService(IAuthRepository authRepository, IConfiguration configuration)
    {
        _authRepository = authRepository;
        _configuration = configuration;
        _smtpHost = _configuration["EmailSettings:SmtpHost"];
        _smtpKey=_configuration["EmailSettings:SmtpKey"];
        _smtpUser=_configuration["EmailSettings:SmtpUser"]; 
    }

    
    
    public string PasswordHash(string plainPassword)
    {
        var passwordHasher = new PasswordHasher<object>();
        string hashedPassword = passwordHasher.HashPassword(null, plainPassword);
        return hashedPassword;
    }

    public async Task SendEmailVerfication(string userId, string userEmail)
    {
       var verifyToken=new VerificationToken(Guid.Parse(userId));

        await _authRepository.AddTokenAsync(verifyToken);

        var email = new MimeMessage();

        email.Body = new TextPart(MimeKit.Text.TextFormat.Html)
        {
            Text = $"<h1>Click to verify your account</h1><a href='https://linkup.runasp.net/auth/verify?token={verifyToken.TokenId.ToString()}'>Verify</a>"
        };

        email.From.Add(MailboxAddress.Parse("saurablovetocode@gmail.com"));
        email.To.Add(MailboxAddress.Parse(userEmail));
        email.Subject = "Linkup Email Verification Link";

        var smtp = new SmtpClient();
        await smtp.ConnectAsync(_smtpHost, _smtpPort, MailKit.Security.SecureSocketOptions.StartTls);
        await smtp.AuthenticateAsync(_smtpUser,_smtpKey);
        await smtp.SendAsync(email);
        await smtp.DisconnectAsync(true);
    }

    public bool VerifyPassword(string plainPassword, string hashedPassword)
    {
        var passwordHasher = new PasswordHasher<object>();
        return passwordHasher.VerifyHashedPassword(null, hashedPassword, plainPassword) == PasswordVerificationResult.Success;
    }

    public async Task VerifyToken(VerificationToken token)
    {
        token.User.UpdateEmailVerificationStatus();
        await _authRepository.RemoveTokenasync(token);
    }
}