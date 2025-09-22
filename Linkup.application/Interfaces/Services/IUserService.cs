namespace Linkup.application.Interfaces.Services;

public interface IUserService
{
    public Task Add(string fullname,string email, string hashedPassword);
}