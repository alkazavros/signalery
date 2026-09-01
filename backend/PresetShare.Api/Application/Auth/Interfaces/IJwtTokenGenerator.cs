using PresetShare.Api.Domain.Users;

namespace PresetShare.Api.Application.Auth.Interfaces
{
    public interface IJwtTokenGenerator
    {
        string GenerateAccessToken(User user);
    }
}
