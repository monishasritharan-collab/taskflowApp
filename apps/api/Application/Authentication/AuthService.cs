using api.Application.Auth.Dtos;
using api.Domain.Entities;
using api.Infrastructure.Persistance;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace api.Application.Auth;

public interface IAuthService
{
    Task<UserResponse> UserregisterAsync(UserRequest request, CancellationToken ct = default);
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

}
