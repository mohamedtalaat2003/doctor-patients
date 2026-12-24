using Task.DTOs;

namespace Task.Interfaces
{
    public interface ILoginService
    {
       ResposeLoginDto Login(RequestLoginDto requestLoginDto);
    }
}
