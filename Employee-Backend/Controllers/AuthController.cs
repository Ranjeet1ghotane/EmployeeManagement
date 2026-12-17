using EmployeeManagement.API.DTOs.Auth;
using EmployeeManagement.API.Interfaces;
using EmployeeManagement.DTOs.Registration;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly IRegistrationEmailService _registrationEmailService;

        public AuthController(IAuthService authService,
            IRegistrationEmailService registrationEmailService)
        {
            _authService = authService;
            _registrationEmailService = registrationEmailService;

        }

        // Send registration verification code.
        [HttpPost("send-verification-code")]
        public async Task<IActionResult> SendVerificationCode(
            SendVerificationCodeDto dto)
        {
            var result =
                await _registrationEmailService.SendVerificationCodeAsync(
                    dto.Email
                );

            if (result != null)
            {
                return BadRequest(new { message = result });
            }

            return Ok(new
            {
                message = "Verification code sent successfully."
            });
        }

        // Verify registration email.
        [HttpPost("verify-email")]
        public async Task<IActionResult> VerifyEmail(
            VerifyRegistrationEmailDto dto)
        {
            var verificationToken =
                await _registrationEmailService.VerifyCodeAsync(
                    dto.Email,
                    dto.Code
                );

            if (verificationToken == null)
            {
                return BadRequest(new
                {
                    message = "Invalid or expired verification code."
                });
            }

            return Ok(new
            {
                message = "Email verified successfully.",
                verificationToken
            });
        }



        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            var result = await _authService.Register(dto);

            if (result != null)
            {
                return BadRequest(new
                {
                    message = result
                });
            }

            return Ok(new
            {
                message = "User registered successfully"
            });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var result = await _authService.Login(dto);

            if (result == null)
            {
                return Unauthorized(new
                {
                    message = "Invalid email or password"
                });
            }

            return Ok(result);
        }
    }
}