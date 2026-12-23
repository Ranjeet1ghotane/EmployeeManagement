using EmployeeManagement.DTOs;
using EmployeeManagement.Interfaces;
using EmployeeManagement.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace EmployeeManagement.Controllers
{
  
    [Authorize(Roles = "Administrator")]
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeService _service;
        public EmployeeController(IEmployeeService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> CreateEmployee(
        EmployeeRequestDto dto)
        {
            var employee = await _service.CreateAsync(dto);

            if (employee == null)
            {
                return NotFound();
            }
            return Ok(employee);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllEmployees()
        {
            var employees = await _service.GetAllAsync();

            return Ok(employees);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetEmpById(int id)
        {
            var employee = await _service.GetEmpById(id);

            if (employee == null)
            {
                return NotFound("Employee not found");
            }
            return Ok(employee);
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteById(int id)
        {
            var result = await _service.DeleteEmpById(id);
            if (result == null)
            {
                return NotFound("Employee not found");
            }
            return Ok(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEmpById(int id, EmployeeRequestDto dto)
        {
            var result = await _service.UpdateEmpById(id, dto);

            if (!result)
            {
                return NotFound("Employee not found");
            }

            return Ok("Employee updated successfully");
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> PatchEmployee(int id,EmployeePatchDto dto)
        {
            var result = await _service.PatchEmployee(id,dto);

            if (result == null)
            {
                return NotFound("Employee not found");
            }

            return Ok(result);
        }

    }
}