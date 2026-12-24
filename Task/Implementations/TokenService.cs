using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Task.DTOs;
using Task.Interfaces;
using Task.Models;

namespace Task.Implementations
{
    public class TokenService : ITokenService
    {
        private readonly IConfiguration _config;

        public TokenService(IConfiguration config)
        {
            _config = config;
        }

        public string CreateAccessToken(Doctor doctor)
        {
            var key = _config["JWT:Key"] ??
                throw new InvalidOperationException("JWT Key missed");

            var issuer = _config["JWT:issu"] ??
                throw new InvalidOperationException("JWT Issuer Missed");

            var audience = _config["JWT:Aud"] ??
                throw new InvalidOperationException("JWT Audience Missed");

            var claims = new List<Claim>
            {
                new (JwtRegisteredClaimNames.Sub, doctor.Id.ToString()),
                new (JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new (JwtRegisteredClaimNames.Email, doctor.Email ?? string.Empty)
            };

            var signKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
            var credentials = new SigningCredentials(signKey, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken
            (
                issuer: issuer,
                audience: audience,
                claims: claims,
                notBefore: DateTime.UtcNow,
                expires: DateTime.UtcNow.AddMinutes(35),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public string CreateRefreshToken()
        {
            return Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
        }

        public string HashToken(string token)
        {
            return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
        }

        public RefreshTokenDto CreateRefreshToken(Doctor doctor, string token)
        {
            var refreshTokenDays = _config.GetValue<int?>("JWT:RefreshTokenDays") ??
                throw new InvalidOperationException("JWT RefreshTokenDays Missed");

            return new RefreshTokenDto
            {
                UserId = doctor.Id,
                TokenHash = HashToken(token),
                ExpiresAtUtc = DateTime.UtcNow.AddDays(refreshTokenDays)
            };
        }
    }
}
