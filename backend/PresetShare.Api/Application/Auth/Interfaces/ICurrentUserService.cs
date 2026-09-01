namespace PresetShare.Api.Application.Auth.Interfaces
{
    public interface ICurrentUserService
    {
        string? UserId { get; }

        bool IsAuthenticated { get; }
    }
}
