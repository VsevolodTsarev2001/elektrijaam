using Microsoft.AspNetCore.Mvc;

namespace elektrijaam.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EmployeesController : ControllerBase
{
    // ---- Локальная "база данных" в памяти ----
    private static readonly List<Employee> Employees = new()
    {
        new Employee { Id = 1, FirstName = "Mari", LastName = "Maasikas", Email = "mari@example.com", Job = "Elektrik", Avatar = "https://i.pravatar.cc/72?u=1" },
        new Employee { Id = 2, FirstName = "Jaan", LastName = "Tamm", Email = "jaan@example.com", Job = "Insener", Avatar = "https://i.pravatar.cc/72?u=2" },
        new Employee { Id = 3, FirstName = "Kati", LastName = "Kask", Email = "kati@example.com", Job = "Logist", Avatar = "https://i.pravatar.cc/72?u=3" }
    };

    // ---- GET api/employees?page=1 ----
    [HttpGet]
    public IActionResult Get([FromQuery] int page = 1)
    {
        const int pageSize = 6;
        var skip = (page - 1) * pageSize;
        var data = Employees.Skip(skip).Take(pageSize).ToList();

        var response = new
        {
            page,
            per_page = pageSize,
            total = Employees.Count,
            total_pages = (int)Math.Ceiling(Employees.Count / (double)pageSize),
            data
        };

        return Ok(response);
    }

    // ---- GET api/employees/5 ----
    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var emp = Employees.FirstOrDefault(e => e.Id == id);
        if (emp == null) return NotFound(new { message = $"Employee {id} not found" });
        return Ok(new { data = emp });
    }

    // ---- POST api/employees ----
    // body: { "name": "John Doe", "job": "Developer" }
    [HttpPost]
    public IActionResult Create([FromBody] CreateEmployeeRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.Name) || string.IsNullOrWhiteSpace(req.Job))
            return BadRequest(new { message = "Name and job are required." });

        var newId = Employees.Any() ? Employees.Max(e => e.Id) + 1 : 1;
        var parts = req.Name.Split(' ', 2);
        var emp = new Employee
        {
            Id = newId,
            FirstName = parts[0],
            LastName = parts.Length > 1 ? parts[1] : "",
            Job = req.Job,
            Email = $"{parts[0].ToLower()}@example.com",
            Avatar = $"https://i.pravatar.cc/72?u={newId}"
        };
        Employees.Add(emp);

        return Ok(new
        {
            id = emp.Id,
            createdAt = DateTime.UtcNow.ToString("o"),
            data = emp
        });
    }

    // ---- PUT api/employees/5 ----
    // body: { "name": "John Updated", "job": "Manager" }
    [HttpPut("{id}")]
    public IActionResult Update(int id, [FromBody] CreateEmployeeRequest req)
    {
        var emp = Employees.FirstOrDefault(e => e.Id == id);
        if (emp == null) return NotFound(new { message = $"Employee {id} not found" });

        if (!string.IsNullOrWhiteSpace(req.Name))
        {
            var parts = req.Name.Split(' ', 2);
            emp.FirstName = parts[0];
            emp.LastName = parts.Length > 1 ? parts[1] : "";
        }

        if (!string.IsNullOrWhiteSpace(req.Job))
            emp.Job = req.Job;

        return Ok(new { updatedAt = DateTime.UtcNow.ToString("o"), data = emp });
    }

    // ---- DELETE api/employees/5 ----
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var emp = Employees.FirstOrDefault(e => e.Id == id);
        if (emp == null) return NotFound(new { message = $"Employee {id} not found" });

        Employees.Remove(emp);
        return Ok(new { message = $"Employee {id} deleted" });
    }

    // ---- Модели ----
    public class Employee
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public string Email { get; set; } = "";
        public string Job { get; set; } = "";
        public string Avatar { get; set; } = "";
    }

    public class CreateEmployeeRequest
    {
        public string Name { get; set; } = "";
        public string Job { get; set; } = "";
    }
}
