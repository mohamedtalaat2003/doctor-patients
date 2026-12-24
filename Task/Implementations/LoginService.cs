using Microsoft.AspNetCore.Identity;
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
    }
}
