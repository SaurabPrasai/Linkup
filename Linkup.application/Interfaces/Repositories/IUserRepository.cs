using Linkup.domain.Entities;

namespace Linkup.application.Interfaces.Repositories;

public interface IUserRepository
{
    public Task CreateAsync(User user);
}