using EmployeeManagement.API.Models;

namespace EmployeeManagement.API.Interfaces
{
    public interface IJwtTokenService
    {
        string GenerateToken(ApplicationUser user);
    }
}