using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using PresetShare.Api.Application.Auth.Interfaces;
using PresetShare.Api.Domain.Users;

namespace PresetShare.Api.Infrastructure.Auth
{
    public class JwtTokenGenerator : IJwtTokenGenerator
    {
        private readonly JwtOptions _jwtOptions;
        private readonly SymmetricSecurityKey _signingKey;
        private readonly JsonWebTokenHandler _tokenHandler;

        public JwtTokenGenerator(IOptions<JwtOptions> jwtOptions)
        {
            _jwtOptions = jwtOptions.Value;
            _signingKey = new(Encoding.UTF8.GetBytes(_jwtOptions.SecretKey));
            _tokenHandler = new();
        }

        public string GenerateAccessToken(User user)
        {
            var claims = new Dictionary<string, object>
            {
                [ClaimTypes.NameIdentifier] = user.Id.ToString(),
                [ClaimTypes.Email] = user.Email,
                [ClaimTypes.Name] = user.UserName,
                [ClaimTypes.Role] = user.UserRole,
                [JwtRegisteredClaimNames.Jti] = Guid.NewGuid().ToString()
            };

            var descriptor = new SecurityTokenDescriptor
            {
                Issuer = _jwtOptions.Issuer,
                Audience = _jwtOptions.Audience,
                Claims = claims,
                Expires = DateTime.UtcNow.AddMinutes(_jwtOptions.AccessTokenExpirationMinutes),
                SigningCredentials = new(_signingKey, SecurityAlgorithms.HmacSha256)
            };

            return _tokenHandler.CreateToken(descriptor);
        }
    }
}
