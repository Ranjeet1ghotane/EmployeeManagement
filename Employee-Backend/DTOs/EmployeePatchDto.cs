namespace EmployeeManagement.DTOs
{
    public class EmployeePatchDto
    {
        public string? FirstName { get; set; }

        public string? LastName { get; set; }

        public string? Email { get; set; }

        public string? PhoneNumber { get; set; }

        public string? Department { get; set; }

        public decimal? Salary { get; set; }
    }
}
