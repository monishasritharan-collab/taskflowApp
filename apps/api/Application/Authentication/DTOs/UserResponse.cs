namespace api.Application.Auth.Dtos;

public sealed class UserResponse
{
    public Guid UserId { get; set; }
    public string Email { get; set; } = null!;
    public string Role { get; set; } = null!;
}
