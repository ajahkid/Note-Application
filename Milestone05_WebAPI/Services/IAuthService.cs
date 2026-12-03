using Milestone05_WebAPI.Dtos;

namespace Milestone05_WebAPI.Services;

public interface IAuthService
{
    Task<AuthResult> RegisterAsync(RegisterRequest request);
    Task<AuthResult> LoginAsync(LoginRequest request);
}
