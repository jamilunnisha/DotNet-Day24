using Microsoft.AspNetCore.Mvc;
using Day24Api.Models;
using Day24Api.Services;
namespace Day24Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentController : ControllerBase
    {
        private readonly StudentService _service = new StudentService();
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_service.GetAll());
        }
        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var student = _service.GetById(id);
            if (student == null) return NotFound("Student not found");
            return Ok(student);
        }
        [HttpPost]
        public IActionResult Create(Student student)
        {
            _service.Add(student);
            return Ok("Student added");
        }
        [HttpPut("{id}")]
        public IActionResult Update(int id, Student student)
        {
            _service.Update(id, student);
            return Ok("Student updated");
        }
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            _service.Delete(id);
            return Ok("Student deleted");
        }
    }
}