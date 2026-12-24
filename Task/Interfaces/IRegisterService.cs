using Task.DTOs;

namespace Task.Interfaces
{
    public interface IRegisterService
    {
        Task<ResponseRegisterDto> Register(RequestRegisterDto requestRegisterDto);
    }
}
