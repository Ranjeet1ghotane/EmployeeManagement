using EmployeeManagement.DTOs;
using EmployeeManagement.Models;

namespace EmployeeManagement.Interfaces
{
    public interface IEmployeeRepository
    {
        Task<Employee> AddAsync(Employee employee);

        Task<List<Employee>> GetAllAsync();

        Task<Employee?> GetEmpById(int id);

        Task<Employee?> DeleteEmpById(int id);

        Task<bool> UpdateEmpById(int id, Employee employee);

        Task<Employee?> PatchEmployee(int id, EmployeePatchDto dto);

        // Get employee using Identity User ID
        Task<Employee?> GetByApplicationUserIdAsync(string userId);
    }
}