using EmployeeManagement.API.Models;

namespace EmployeeManagement.API.Interfaces
{
    public interface IJwtTokenService
    {
        Task<string> GenerateToken(ApplicationUser user);
    }
}