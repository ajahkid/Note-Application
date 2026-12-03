using Milestone05_WebAPI.Dtos;

namespace Milestone05_WebAPI.Services;

public enum AuthStatus
{
    Success,
    Invalid,
    Conflict,
    Unauthorized
}

public class AuthResult
{
    public AuthStatus Status { get; }
    public AuthResponse? Response { get; }
    public List<string> Errors { get; }

    public AuthResult(AuthStatus status, AuthResponse? response = null, List<string>? errors = null)
    {
        Status = status;
        Response = response;
        Errors = errors ?? new List<string>();
    }
}
