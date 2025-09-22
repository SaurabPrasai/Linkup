using Linkup.domain.Entities;

namespace Linkup.application.Interfaces.Repositories;

public interface IAuthRepository
{
    public Task RegisterAsync(User user);

    public Task AddTokenAsync(VerificationToken token);
    public Task RemoveTokenasync(VerificationToken token);

}