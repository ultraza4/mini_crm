using Microsoft.EntityFrameworkCore;
using MiniCrm.Api.Data;
using MiniCrm.Api.Models;

namespace MiniCrm.Api.Repositories;

public class AuthRepository : IAuthRepository
{
    private readonly AppDbContext _context;

    public AuthRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Employee?> AuthenticateAsync(string fullName, string password)
    {
        return await _context.Employees
            .FirstOrDefaultAsync(e => e.FullName == fullName && e.PasswordHash == password);
    }
}
