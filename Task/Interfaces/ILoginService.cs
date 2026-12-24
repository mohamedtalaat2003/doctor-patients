using Task.DTOs;

namespace Task.Interfaces
{
    public interface ILoginService
    {
        Task<ResposeLoginDto?> Login(RequestLoginDto requestLoginDto);
        Task<ResposeLoginDto?> Refresh(RequestRefreshTokenDto requestRefreshTokenDto);
        Task<bool> Logout(RequestRefreshTokenDto requestRefreshTokenDto);
    }
}
