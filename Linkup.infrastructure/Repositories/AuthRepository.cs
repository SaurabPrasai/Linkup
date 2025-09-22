using Linkup.application.Interfaces.Repositories;
using Linkup.domain.Entities;

namespace Linkup.infrastructure.Repositories;

public class AuthRepository:IAuthRepository
{
    private readonly AppDbContext _dbContext;

    public AuthRepository(AppDbContext context)
    {
        _dbContext = context;
    }

    public async Task AddTokenAsync(VerificationToken token)
    {
        _dbContext.VerificationTokens.Add(token);
        await _dbContext.SaveChangesAsync();
    }

    public Task RegisterAsync(User user)
    {
        throw new NotImplementedException();
    }

    public async Task RemoveTokenasync(VerificationToken token)
    {
        _dbContext.VerificationTokens.Remove(token);
        await _dbContext.SaveChangesAsync();
    }
}