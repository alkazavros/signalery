namespace PresetShare.Api.Application.Auth.Interfaces
{
    public interface ICurrentUserService
    {
        string? UserId { get; }

        string? Role { get; }

        bool IsAuthenticated { get; }

        bool IsInRole(string role);
    }
}
