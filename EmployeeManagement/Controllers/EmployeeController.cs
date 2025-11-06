using EmployeeManagement.Models;
using EmployeeManagement.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeService _service;
        public EmployeeController(IEmployeeService service) => _service = service;
        [HttpGet]
        public IActionResult GetAll() => Ok(_service.GetEmployees());
 
        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var e = _service.GetEmployee(id);
            if (e == null) return NotFound();
            return Ok(e);
        }
        [HttpPost]
        public IActionResult Create([FromBody] Employee emp)
        {
            _service.AddEmployee(emp);
            return CreatedAtAction(nameof(Get), new { id = emp.Id }, emp);
        }
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Employee emp)
        {
            if (id != emp.Id) return BadRequest();
            _service.UpdateEmployee(emp);
            return NoContent();
        }
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            _service.DeleteEmployee(id);
            return NoContent();
        }
    }
}
