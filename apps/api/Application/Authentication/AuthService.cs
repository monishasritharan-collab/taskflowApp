using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using api.Application.Auth.Dtos;
using api.Domain.Entities;
using api.Infrastructure.Persistance;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace api.Application.Auth;

public interface IAuthService
{
    Task<UserResponse> UserregisterAsync(UserRequest request, CancellationToken ct = default);
    Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken ct = default);

}

public sealed class AuthService : IAuthService
{
    private readonly AppDbContext _db;
    private readonly PasswordHasher<User> _passwordHasher = new();
    public AuthService(AppDbContext appDb)
    {
        _db = appDb;
    }
    public async Task<UserResponse> UserregisterAsync(UserRequest request, CancellationToken ct = default)
    {

        var email = request.Email.Trim().ToLowerInvariant();

        var exists = await _db.Users.AnyAsync(user => user.Email == email, ct);

        if (exists)
        {
            throw new InvalidOperationException("EMAIL already exists");
        }

        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = email,
            Role = "User",
            CreatedAt = DateTime.UtcNow
        };

        user.Password = _passwordHasher.HashPassword(user, request.Password);

        _db.Users.Add(user);

        await _db.SaveChangesAsync(ct);

        return new UserResponse
        {
            UserId = user.Id,
            Email = user.Email,
            Role = user.Role
        };
    }


    public async Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken ct = default)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        var user = await _db.Users.FirstOrDefaultAsync(user => user.Email == email) ?? throw new InvalidOperationException("Invalid Credentials");

        var passwordVerification = new PasswordHasher<User>()
        .VerifyHashedPassword(user, user.Password, request.Password);

        if (passwordVerification != PasswordVerificationResult.Success)
            throw new InvalidOperationException("INVALID_CREDENTIALS");

        //Generate JWT token
        var tokenhandler = new JwtSecurityTokenHandler();
        var key = Encoding.ASCII.GetBytes("TaskFlowSuperSecretKey_2026_ChangeInProduction_123!");
        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new Claim[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role)
        }),
            Expires = DateTime.UtcNow.AddHours(4),
            SigningCredentials = new SigningCredentials(
            new SymmetricSecurityKey(key),
            SecurityAlgorithms.HmacSha256Signature)
        };

        var token = tokenhandler.CreateToken(tokenDescriptor);
        var jwtToken = tokenhandler.WriteToken(token);

        return new LoginResponse
        {
            Token = jwtToken,
            Email = user.Email,
            Role = user.Role
        };
    }
}
