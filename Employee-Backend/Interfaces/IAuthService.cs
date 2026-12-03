using EmployeeManagement.API.DTOs.Auth;

namespace EmployeeManagement.API.Interfaces
{
    public interface IAuthService
    {
        Task<string?> Register(RegisterDto dto);

        Task<AuthResponseDto?> Login(LoginDto dto);
    }
}