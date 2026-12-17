
using EmployeeManagement.API.DTOs.Auth;
using EmployeeManagement.API.Interfaces;
using EmployeeManagement.API.Models;
using EmployeeManagement.Interfaces;
using EmployeeManagement.Models;
using Microsoft.AspNetCore.Identity;

namespace EmployeeManagement.API.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IJwtTokenService _jwtTokenService;
        private readonly IEmployeeRepository _employeeRepository;
        private readonly IRegistrationEmailService _registrationEmailService;

        public AuthService(
            UserManager<ApplicationUser> userManager,
            IJwtTokenService jwtTokenService,
            IEmployeeRepository employeeRepository,
             IRegistrationEmailService registrationEmailService)
        {
            _userManager = userManager;
            _jwtTokenService = jwtTokenService;
            _employeeRepository = employeeRepository;
            _registrationEmailService = registrationEmailService;
        }

        public async Task<string?> Register(RegisterDto dto)
        {
            var existingUser = await _userManager.FindByEmailAsync(dto.Email);

            if (existingUser != null)
            {
                return "Email already registered";
            }

            // Validate email verification proof.
            bool isVerified =
                await _registrationEmailService.ConsumeVerificationAsync(
                    dto.Email,
                    dto.VerificationToken
                );

            if (!isVerified)
            {
                return "Please verify your email before registering.";
            }

            var user = new ApplicationUser
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                UserName = dto.Email,
                PhoneNumber = dto.PhoneNumber
            };

            // Create Identity user
            var result = await _userManager.CreateAsync(
                user,
                dto.Password
            );

            if (!result.Succeeded)
            {
                return string.Join(
                    ", ",
                    result.Errors.Select(e => e.Description)
                );
            }

            // Assign Employee role
            var roleResult = await _userManager.AddToRoleAsync(
                user,
                "Employee"
            );

            if (!roleResult.Succeeded)
            {
                await _userManager.DeleteAsync(user);

                return string.Join(
                    ", ",
                    roleResult.Errors.Select(e => e.Description)
                );
            }

            // Create Employee record and link it to Identity user
            try
            {
                var employee = new Employee
                {
                    FirstName = dto.FirstName,
                    LastName = dto.LastName,
                    Email = dto.Email,
                    PhoneNumber = dto.PhoneNumber,
                    Department = dto.Department,
                    Salary = 0m,

                    ApplicationUserId = user.Id
                };

                await _employeeRepository.AddAsync(employee);
            }
            catch
            {
                await _userManager.RemoveFromRoleAsync(user, "Employee");
                await _userManager.DeleteAsync(user);

                return "Unable to create employee profile";
            }

            return null;
        }

        public async Task<AuthResponseDto?> Login(LoginDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);

            if (user == null)
            {
                return null;
            }

            var isPasswordValid = await _userManager.CheckPasswordAsync(
                user,
                dto.Password
            );

            if (!isPasswordValid)
            {
                return null;
            }

            var roles = await _userManager.GetRolesAsync(user);
           
            if (!roles.Any())
            {
                return null;
            }

            var token = await _jwtTokenService.GenerateToken(user);

            var role = roles.FirstOrDefault();

            return new AuthResponseDto
            {
                Token = token,
                Email = user.Email!,
                Role = role ?? "",
                Expiration = DateTime.UtcNow.AddMinutes(60)
            };
        }
    }
}
