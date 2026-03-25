using Microsoft.AspNetCore.Mvc;
using StudentRecordSystem.Models;
using StudentRecordSystem.Services;

namespace StudentRecordSystem.Controllers
{
    [ApiController]
    [Route("api/courses")]
    public class CoursesController : ControllerBase
    {
        private readonly ICourseService _service;

        public CoursesController(ICourseService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _service.GetAll());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            return Ok(await _service.GetById(id));
        }

        [HttpGet("{id}/modules")]
        public async Task<IActionResult> Modules(int id)
        {
            return Ok(await _service.GetModules(id));
        }

        [HttpGet("{id}/students")]
        public async Task<IActionResult> Students(int id)
        {
            return Ok(await _service.GetStudents(id));
        }

        [HttpPost]
        public async Task<IActionResult> Create(Course c)
        {
            await _service.Create(c);
            return Ok(c);
        }

        [HttpPost("{id}/modules")]
        public async Task<IActionResult> AddModule(int id, Module m)
        {
            await _service.AddModule(id, m);
            return Ok(m);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Course c)
        {
            await _service.Update(id, c);
            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.Delete(id);
            return Ok();
        }

        [HttpPost("bulk")]
        public async Task<IActionResult> Bulk(List<Course> list)
        {
            await _service.BulkInsert(list);
            return Ok(list);
        }

        [HttpGet("with-details")]
        public async Task<IActionResult> WithDetails()
        {
            return Ok(await _service.WithDetails());
        }

        [HttpGet("count")]
        public async Task<IActionResult> Count()
        {
            return Ok(await _service.Count());
        }

        [HttpGet("total-credits")]
        public async Task<IActionResult> TotalCredits()
        {
            return Ok(await _service.TotalCredits());
        }

        [HttpGet("top-enrolled")]
        public async Task<IActionResult> TopEnrolled()
        {
            return Ok(await _service.TopEnrolled());
        }
    }
}