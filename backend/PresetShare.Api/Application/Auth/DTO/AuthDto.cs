namespace PresetShare.Api.Application.Auth.DTO
{
    public sealed record RegisterRequest(
        string Email,
        string Password,
        string UserName
    );

    public sealed record LoginRequest(
        string Email,
        string Password
    );

    public sealed record AuthResponse(
        string AccessToken,
        string UserId,
        string Email,
        string UserName,
        string UserRole
    );
}
