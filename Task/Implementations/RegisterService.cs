using Microsoft.AspNetCore.Identity;
using Task.DTOs;
using Task.Interfaces;
using Task.Models;

namespace Task.Implementations
{
    public class RegisterService : IRegisterService
    {
        private readonly UserManager<Doctor> _userManager;

        public RegisterService(UserManager<Doctor> userManager)
        {
            _userManager = userManager;
        }

        public async Task<ResponseRegisterDto> Register(RequestRegisterDto requestRegisterDto)
        {
            var doctor = new Doctor
            {
                Name = requestRegisterDto.Name!,
                Email = requestRegisterDto.Email,
                UserName = requestRegisterDto.Email
            };

            // UserManager hashes the password before saving the doctor
            var result = await _userManager.CreateAsync(doctor, requestRegisterDto.Password!);

            if (!result.Succeeded)
            {
                return new ResponseRegisterDto
                {
                    Succeeded = false,
                    Message = "Registration failed",
                    Errors = result.Errors.Select(e => e.Description).ToList()
                };
            }

            return new ResponseRegisterDto
            {
                Succeeded = true,
                Message = "Registration successful"
            };
        }
    }
}
