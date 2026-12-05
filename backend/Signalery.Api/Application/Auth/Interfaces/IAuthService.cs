using Signalery.Api.Application.Auth.DTO;

namespace Signalery.Api.Application.Auth.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken);

        Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken);
    }
}
