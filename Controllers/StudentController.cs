using Microsoft.AspNetCore.Mvc;
using StudentRecordSystem.Models;
using StudentRecordSystem.Services;

namespace StudentRecordSystem.Controllers
{
    [ApiController]
    [Route("api/students")]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentService _service;

        public StudentsController(IStudentService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _service.GetAll());

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id) => Ok(await _service.GetById(id));

        [HttpGet("{id}/courses")]
        public async Task<IActionResult> Courses(int id) => Ok(await _service.GetCourses(id));

        [HttpPost]
        public async Task<IActionResult> Create(Student s)
        {
            await _service.Create(s);
            return Ok(s);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Student s)
        {
            await _service.Update(id, s);
            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.Delete(id);
            return Ok();
        }

        [HttpPost("bulk")]
        public async Task<IActionResult> Bulk(List<Student> s)
        {
            await _service.BulkInsert(s);
            return Ok(s);
        }

        [HttpGet("with-courses")]
        public async Task<IActionResult> WithCourses() => Ok(await _service.WithCourses());

        [HttpGet("count")]
        public async Task<IActionResult> Count() => Ok(await _service.Count());

        [HttpGet("full-details")]
        public async Task<IActionResult> Full() => Ok(await _service.FullDetails());
    }
}