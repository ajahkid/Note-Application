using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Milestone05_WebAPI.Dtos;
using Milestone05_WebAPI.Models;

namespace Milestone05_WebAPI.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<AppUser> _users;
    private readonly JwtSettings _jwtSettings;

    public AuthService(UserManager<AppUser> users, IOptions<JwtSettings> jwtSettings)
    {
        _users = users;
        _jwtSettings = jwtSettings.Value;
    }

    public async Task<AuthResult> RegisterAsync(RegisterRequest request)
    {
        string username = request.Username.Trim();
        AppUser user = new AppUser
        {
            UserName = username
        };

        IdentityResult result = await _users.CreateAsync(user, request.Password);
        if (!result.Succeeded)
        {
            List<string> errors = result.Errors.Select(error => error.Description).ToList();
            bool usernameExists = result.Errors.Any(error => error.Code == "DuplicateUserName");
            AuthStatus status = usernameExists ? AuthStatus.Conflict : AuthStatus.Invalid;
            return new AuthResult(status, errors: errors);
        }

        return new AuthResult(AuthStatus.Success, CreateResponse(user));
    }

    public async Task<AuthResult> LoginAsync(LoginRequest request)
    {
        AppUser? user = await _users.FindByNameAsync(request.Username.Trim());
        if (user == null || !await _users.CheckPasswordAsync(user, request.Password))
        {
            return new AuthResult(AuthStatus.Unauthorized);
        }

        return new AuthResult(AuthStatus.Success, CreateResponse(user));
    }

    private AuthResponse CreateResponse(AppUser user)
    {
        List<Claim> claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.UserName!)
        };

        SymmetricSecurityKey key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Key));
        SigningCredentials credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        JwtSecurityToken token = new JwtSecurityToken(
            issuer: _jwtSettings.Issuer,
            audience: _jwtSettings.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(_jwtSettings.ExpirationMinutes),
            signingCredentials: credentials);

        return new AuthResponse
        {
            Token = new JwtSecurityTokenHandler().WriteToken(token),
            Username = user.UserName!
        };
    }
}
