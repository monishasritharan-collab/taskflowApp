namespace api.Application.Auth.Dtos;

public sealed class UserRequest
{
    public string Email { get; set; } = null!;
    public string Password { get; set; } = null!;
}
