
using EmployeeManagement.DTOs;
using EmployeeManagement.Models;

namespace EmployeeManagement.Interfaces
{
    public interface IEmployeeService
    {
        Task<EmployeeResponseDto> CreateAsync(EmployeeRequestDto dto);

        Task<List<EmployeeResponseDto>> GetAllAsync();

        Task<EmployeeResponseDto?> GetEmpById(int id);

        Task<EmployeeResponseDto?> DeleteEmpById(int id);

        Task<bool> UpdateEmpById(int id, EmployeeRequestDto dto);

        Task<EmployeeResponseDto?> PatchEmployee(
            int id,
            EmployeePatchDto dto);

        // Employee's own profile
        Task<EmployeeProfileDto?> GetMyProfileAsync(string userId);
    }
}
    