using EmployeeManagement.API.Interfaces;
using EmployeeManagement.DTOs.Forget_Password;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.API.Controllers
{
    
    // Handles HTTP requests related to forgot password,
    //verification code validation, and password reset.
    
    [ApiController]
    [Route("api/[controller]")]
    public class PasswordController : ControllerBase
    {
        private readonly IPasswordService _passwordService;

        /// <summary>
        /// Initializes PasswordController with PasswordService.
        /// </summary>
        public PasswordController(IPasswordService passwordService)
        {
            _passwordService = passwordService;
        }

        /// <summary>
        /// Generates a verification code and sends it to the employee's email.
        /// </summary>
        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword(
            [FromBody] ForgotPasswordDto dto)
        {
            var result = await _passwordService.ForgotPasswordAsync(
                dto.Email
            );

            return Ok(new { message = result });
        }

        /// <summary>
        /// Verifies the code entered by the employee.
        /// </summary>
        [HttpPost("verify-code")]
        public async Task<IActionResult> VerifyCode(
            [FromBody] VerifyCodeDto dto)
        {
            bool isValid = await _passwordService.VerifyCodeAsync(
                dto.Email,
                dto.Code
            );

            if (!isValid)
            {
                return BadRequest(new
                {
                    message = "Invalid or expired verification code."
                });
            }

            return Ok(new
            {
                message = "Verification code verified successfully."
            });
        }

        /// <summary>
        /// Resets the employee's password after code verification.
        /// </summary>
        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword(
            [FromBody] ResetPasswordDto dto)
        {
            var result = await _passwordService.ResetPasswordAsync(
                dto.Email,
                dto.Code,
                dto.NewPassword
            );

            if (result != null)
            {
                return BadRequest(new { message = result });
            }

            return Ok(new
            {
                message = "Password reset successfully."
            });
        }
    }
}
