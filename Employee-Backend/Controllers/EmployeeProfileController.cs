
using EmployeeManagement.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EmployeeManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Employee")]
    public class EmployeeProfileController : ControllerBase
    {
        private readonly IEmployeeService _service;

        public EmployeeProfileController(
            IEmployeeService service)
        {
            _service = service;
        }

        [HttpGet("my-profile")]
        public async Task<IActionResult> GetMyProfile()
        {
            // Get logged-in user's Identity ID from JWT
            var userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier
            );

            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            // Retrieve employee's own profile
            var employee = await _service.GetMyProfileAsync(userId);

            if (employee == null)
            {
                return NotFound("Employee profile not found");
            }

            return Ok(employee);
        }
    }
}
