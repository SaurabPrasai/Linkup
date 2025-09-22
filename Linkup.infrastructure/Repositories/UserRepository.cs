using Linkup.application.Interfaces.Repositories;
using Linkup.domain.Entities;

namespace Linkup.infrastructure.Repositories;

public class UserRepository:IUserRepository
{
    private readonly AppDbContext _dbContext;

    public UserRepository(AppDbContext context)
    {
        _dbContext=context;
    }
    public async Task CreateAsync(User user)
    {
        _dbContext.Users.Add(user);
    
    }
}