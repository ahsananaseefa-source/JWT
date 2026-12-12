using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JWT_OPERATIONS.Controllers
{
    public record Employee(int Id, string Name, string Department);

    public record CreateEmployeeDto(string Name, string Department);

    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class EmployeesController : ControllerBase
    {
        // In-memory sample data (resets when the app restarts)
        private static readonly List<Employee> _employees = new()
        {
            new Employee(1, "Ahsan", "Engineering"),
            new Employee(2, "Priya", "HR"),
            new Employee(3, "Rahul", "Finance")
        };

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_employees);
        }

        [HttpGet("{id:int}")]
        public IActionResult GetById(int id)
        {
            var employee = _employees.FirstOrDefault(e => e.Id == id);

            if (employee == null)
                return NotFound();

            return Ok(employee);
        }

        [HttpPost]
        public IActionResult Create([FromBody] CreateEmployeeDto dto)
        {
            var newId = _employees.Count == 0 ? 1 : _employees.Max(e => e.Id) + 1;
            var employee = new Employee(newId, dto.Name, dto.Department);

            _employees.Add(employee);

            return CreatedAtAction(nameof(GetById), new { id = employee.Id }, employee);
        }
    }
}