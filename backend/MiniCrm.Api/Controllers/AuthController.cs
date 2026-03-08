using Microsoft.AspNetCore.Mvc;
using MiniCrm.Api.Models;
using MiniCrm.Api.Repositories;

namespace MiniCrm.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthRepository _authRepository;

    public AuthController(IAuthRepository authRepository)
    {
        _authRepository = authRepository;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var employee = await _authRepository.AuthenticateAsync(request.FullName, request.Password);

        if (employee == null)
        {
            return Unauthorized("Invalid credentials");
        }

        return Ok(employee);
    }
}

public class LoginRequest
{
    public string FullName { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
