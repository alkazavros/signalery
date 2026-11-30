using Signalery.Api.Domain.Users;

namespace Signalery.Api.Application.Auth.Interfaces
{
    public interface IJwtTokenGenerator
    {
        string GenerateAccessToken(User user);
    }
}
