using Task.DTOs;
using Task.Models;

namespace Task.Interfaces
{
    public interface ITokenService
    {
        string CreateAccessToken(Doctor doctor);
        string CreateRefreshToken();
        string HashToken(string token);
        RefreshTokenDto CreateRefreshToken(Doctor doctor, string token);
    }
}
