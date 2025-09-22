using Linkup.application.Interfaces.Repositories;
using Linkup.application.Interfaces.Services;
using Linkup.domain.Entities;


namespace Linkup.application.Services;

public class UserService:IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IAuthService _authService;

    public UserService(IUserRepository userRepository, IAuthService authService)
    {
        _userRepository = userRepository;
        _authService = authService;
    }
    public async Task Add(string fullname,string email, string hashedPassword)
    {
        User user = new User(fullname, email, hashedPassword);
        await _userRepository.CreateAsync(user);
        await _authService.SendEmailVerfication(user.Id.ToString(),email);

    }
}