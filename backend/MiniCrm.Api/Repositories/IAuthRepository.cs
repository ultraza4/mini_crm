using MiniCrm.Api.Models;

namespace MiniCrm.Api.Repositories;

public interface IAuthRepository
{
    Task<Employee?> AuthenticateAsync(string fullName, string password);
}
