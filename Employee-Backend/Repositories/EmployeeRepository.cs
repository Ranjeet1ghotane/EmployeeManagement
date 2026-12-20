
using EmployeeManagement.DTOs;
using EmployeeManagement.Interfaces;
using EmployeeManagement.Models;
using EmployeeManagement.API.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using EmployeeManagement.API.Models;

namespace EmployeeManagement.Repositories
{
    public class EmployeeRepository:IEmployeeRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        public EmployeeRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<Employee> AddAsync(Employee employee)
        {
            await _context.Employees.AddAsync(employee);

            await _context.SaveChangesAsync();

            return employee;
        }

        public async Task<Employee?> DeleteEmpById(int id)
        {
            Console.WriteLine("Step 1: Finding employee");

            var employee = await _context.Employees.FindAsync(id);

            if (employee == null)
                return null;

            Console.WriteLine("Step 2: Finding Identity user");

            var user = string.IsNullOrEmpty(employee.ApplicationUserId)
                ? null
                : await _userManager.FindByIdAsync(employee.ApplicationUserId);

            Console.WriteLine("Step 3: Deleting employee");

            _context.Employees.Remove(employee);
            await _context.SaveChangesAsync();

            Console.WriteLine("Step 4: Deleting Identity user");

            if (user != null)
            {
                var result = await _userManager.DeleteAsync(user);

                if (!result.Succeeded)
                {
                    throw new Exception(
                        string.Join(", ",
                            result.Errors.Select(e => e.Description))
                    );
                }
            }

            Console.WriteLine("Step 5: Deletion completed");

            return employee;
        }
        public async Task<List<Employee>> GetAllAsync()
        {
            return await _context.Employees.ToListAsync();
        }

        public async Task<Employee?> GetEmpById(int id)
        {
            return await _context.Employees.FindAsync(id);
        }

        public async Task<Employee?> PatchEmployee(int id, EmployeePatchDto dto)
        {
            var emp = await _context.Employees.FindAsync(id);
            if(emp == null)
            
                return null ;
            
            emp.FirstName = dto.FirstName ?? emp.FirstName;
            emp.LastName = dto.LastName ?? emp.LastName;
            emp.Email = dto.Email ?? emp.Email;
            emp.PhoneNumber = dto.PhoneNumber ?? emp.PhoneNumber;
            emp.Department = dto.Department ?? emp.Department;
            emp.Salary = dto.Salary ?? emp.Salary;

            await _context.SaveChangesAsync();
            return emp;
        }

        public async Task<bool> UpdateEmpById(int id, Employee employee)
        {
            var Emp = await _context.Employees.FindAsync(id);

            if (Emp == null)
            {
                return false;
            }

            Emp.FirstName = employee.FirstName;
            Emp.LastName = employee.LastName;
            Emp.Email = employee.Email;
            Emp.PhoneNumber = employee.PhoneNumber;
            Emp.Department = employee.Department;
            Emp.Salary = employee.Salary;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<Employee?> GetByApplicationUserIdAsync(string userId)
        {
            return await _context.Employees
                .FirstOrDefaultAsync(e => e.ApplicationUserId == userId);
        }
    }
}
