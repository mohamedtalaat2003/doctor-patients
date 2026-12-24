using Task.DTOs;

namespace Task.Interfaces
{
    public interface ILoginService
    {
        Task<ResposeLoginDto?> Login(RequestLoginDto requestLoginDto);
    }
}
