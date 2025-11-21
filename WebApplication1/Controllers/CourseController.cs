using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.models;

namespace WebApplication1.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class CourseController : ControllerBase
    {
        private readonly SchoolContext _context;

        public CourseController(SchoolContext context)
        {
            _context = context;
        }

        // GET: api/Course
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var list = await _context.Courses
                                    .Where(c => !c.IsDeleted)
                                    .ToListAsync();

            return Ok(list);
        }

        // GET: api/Course/5
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var data = await _context.Courses
                                    .Where(c => c.Id == id && !c.IsDeleted)
                                    .FirstOrDefaultAsync();

            if (data == null)
                return NotFound();

            return Ok(data);
        }

        // POST: api/Course
        [HttpPost]
        public async Task<IActionResult> Create(Course request)
        {
            _context.Courses.Add(request);
            await _context.SaveChangesAsync();

            return Ok(request);
        }

        // PUT: api/Course/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Course request)
        {
            var data = await _context.Courses.FindAsync(id);

            if (data == null || data.IsDeleted)
                return NotFound();

            data.CourseName = request.CourseName;

            await _context.SaveChangesAsync();

            return Ok(data);
        }

        // DELETE LÓGICO: api/Course/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var data = await _context.Courses.FindAsync(id);

            if (data == null || data.IsDeleted)
                return NotFound();

            data.IsDeleted = true; // SOFT DELETE
            await _context.SaveChangesAsync();

            return Ok(new { message = "Course removed logically" });
        }
    }
}
