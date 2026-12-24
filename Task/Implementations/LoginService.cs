using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Task.DTOs;
using Task.Interfaces;
using Task.Models;

namespace Task.Implementations
{
    public class LoginService : ILoginService
    {
        private readonly UserManager<Doctor> _userManager;
        private readonly ITokenService _tokenService;
        private readonly TaskContext _db;

        public LoginService(UserManager<Doctor> userManager, ITokenService tokenService, TaskContext db)
        {
            _userManager = userManager;
            _tokenService = tokenService;
            _db = db;
        }

        public async Task<ResposeLoginDto?> Login(RequestLoginDto requestLoginDto)
        {
            var doctor = await _userManager.FindByEmailAsync(requestLoginDto.Email!);

            if (doctor is null)
                return null;

            var isPasswordCorrect = await _userManager.CheckPasswordAsync(doctor, requestLoginDto.Password!);

            if (!isPasswordCorrect)
                return null;

            var accessToken = _tokenService.CreateAccessToken(doctor);
            var refreshToken = _tokenService.CreateRefreshToken();
            var refreshTokenDto = _tokenService.CreateRefreshToken(doctor, refreshToken);

            // Only the hash is saved, the doctor receives the real refresh token
            _db.RefreshTokens.Add(new RefreshToken
            {
                UserId = refreshTokenDto.UserId,
                TokenHash = refreshTokenDto.TokenHash,
                ExpiresAtUtc = refreshTokenDto.ExpiresAtUtc
            });
            await _db.SaveChangesAsync();

            return new ResposeLoginDto
            {
                Token = accessToken,
                RefreshToken = refreshToken
            };
        }

        public async Task<ResposeLoginDto?> Refresh(RequestRefreshTokenDto requestRefreshTokenDto)
        {
            var tokenHash = _tokenService.HashToken(requestRefreshTokenDto.RefreshToken!);

            var oldToken = await _db.RefreshTokens
                .Include(t => t.User)
                .SingleOrDefaultAsync(t => t.TokenHash == tokenHash &&
                    t.RevocedAtUtc == null &&
                    t.ExpiresAtUtc > DateTime.UtcNow);

            if (oldToken is null)
                return null;

            var accessToken = _tokenService.CreateAccessToken(oldToken.User);
            var refreshToken = _tokenService.CreateRefreshToken();
            var refreshTokenDto = _tokenService.CreateRefreshToken(oldToken.User, refreshToken);

            var newToken = new RefreshToken
            {
                Id = Guid.NewGuid(),
                UserId = refreshTokenDto.UserId,
                TokenHash = refreshTokenDto.TokenHash,
                ExpiresAtUtc = refreshTokenDto.ExpiresAtUtc
            };

            oldToken.RevocedAtUtc = DateTime.UtcNow;
            oldToken.ReplacedByTokenId = newToken.Id;

            _db.RefreshTokens.Add(newToken);
            await _db.SaveChangesAsync();

            return new ResposeLoginDto
            {
                Token = accessToken,
                RefreshToken = refreshToken
            };
        }

        public async Task<bool> Logout(RequestRefreshTokenDto requestRefreshTokenDto)
        {
            var tokenHash = _tokenService.HashToken(requestRefreshTokenDto.RefreshToken!);

            var savedToken = await _db.RefreshTokens
                .SingleOrDefaultAsync(t => t.TokenHash == tokenHash && t.RevocedAtUtc == null);

            if (savedToken is null)
                return false;

            savedToken.RevocedAtUtc = DateTime.UtcNow;
            await _db.SaveChangesAsync();

            return true;
        }
    }
}
