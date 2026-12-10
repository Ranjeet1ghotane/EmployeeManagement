using EmployeeManagement.Interfaces;
using EmployeeManagement.DTOs;
using EmployeeManagement.Models;

namespace EmployeeManagement.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _repository;
        public EmployeeService(IEmployeeRepository repository)
        {
            _repository = repository;
        }

        public async Task<EmployeeResponseDto> CreateAsync(
            EmployeeRequestDto dto)
        {
            // Convert DTO into Employee Model
            var employee = new Employee
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                PhoneNumber = dto.PhoneNumber,
                Department = dto.Department,
                Salary = dto.Salary
            };

            // Send Employee Model to Repository
            var result = await _repository.AddAsync(employee);

            // Convert saved Employee Model into Response DTO
            return new EmployeeResponseDto
            {
                Id = result.Id,
                FirstName = result.FirstName,
                LastName = result.LastName,
                Email = result.Email,
                PhoneNumber = result.PhoneNumber,
                Department = result.Department,
                Salary = result.Salary
            };
        }

        public async Task<EmployeeResponseDto?> DeleteEmpById(int id)
        {
            var result = await _repository.DeleteEmpById(id);
            if (result == null)
            {
                return null;
            }

            return new EmployeeResponseDto
            {
                Id = result.Id,
                FirstName = result.FirstName,
                LastName = result.LastName,
                Email = result.Email,
                PhoneNumber = result.PhoneNumber,
                Department = result.Department,
                Salary = result.Salary
            };


        }

        public async Task<List<EmployeeResponseDto>> GetAllAsync()
        {
            var employees = await _repository.GetAllAsync();

            return employees.Select(employee => new EmployeeResponseDto
            {
                Id = employee.Id,
                FirstName = employee.FirstName,
                LastName = employee.LastName,
                Email = employee.Email,
                PhoneNumber = employee.PhoneNumber,
                Department = employee.Department,
                Salary = employee.Salary
            }).ToList();

        }

        public async Task<EmployeeResponseDto?> GetEmpById(int id)
        {
            var employee = await _repository.GetEmpById(id);
            if (employee == null)
            {
                return null;
            }

            return new EmployeeResponseDto
            {
                Id = employee.Id,
                FirstName = employee.FirstName,
                LastName = employee.LastName,
                Email = employee.Email,
                PhoneNumber = employee.PhoneNumber,
                Department = employee.Department,
                Salary = employee.Salary
            };
        }

        public async Task<EmployeeResponseDto?> PatchEmployee(int id, EmployeePatchDto dto)
        {
            var result = await _repository.PatchEmployee(id,dto);
            if (result == null)
                return null;

            var response = new EmployeeResponseDto
            {
                Id= result.Id,
                FirstName = result.FirstName,
                LastName = result.LastName,
                Email = result.Email,
                PhoneNumber = result.PhoneNumber,
                Department = result.Department,
                Salary = result.Salary
            }
            ; return response;

        }

        public async Task<bool> UpdateEmpById(int id, EmployeeRequestDto dto)
        {
            var employee = new Employee
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                PhoneNumber = dto.PhoneNumber,
                Department = dto.Department,
                Salary = dto.Salary
            };

            var result = await _repository.UpdateEmpById(id, employee);

            if (!result)
            {
                return false;
            }

            return true;
        }

        public async Task<EmployeeProfileDto?> GetMyProfileAsync(
    string userId)
        {
            var employee = await _repository
                .GetByApplicationUserIdAsync(userId);

            if (employee == null)
            {
                return null;
            }

            return new EmployeeProfileDto
            {
                FirstName = employee.FirstName,
                LastName = employee.LastName,
                Email = employee.Email,
                PhoneNumber = employee.PhoneNumber,
                Department = employee.Department,
                Salary = employee.Salary
            };
        }
    }
}
