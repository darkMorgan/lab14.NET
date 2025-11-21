using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

using WebApplication1.models;
using WebApplication1.Requests;


namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GradeController : ControllerBase
    {
        private readonly SchoolContext _context;

        public GradeController(SchoolContext context)
        {
            _context = context;
        }

        // GET: api/Grade
        [HttpGet]
        public async Task<ActionResult<IEnumerable<GradeResponseGet>>> GetGrades()
        {
            var grades = await _context.Grades
                .Where(g => !g.IsDeleted)
                .Select(g => new GradeResponseGet
                {
                    Id = g.Id,
                    GradeName = g.GradeName
                })
                .ToListAsync();

            return Ok(grades);
        }

        // POST: api/Grade
        [HttpPost]
        public async Task<ActionResult<GradeResponseGet>> CreateGrade(GradeInsertRequest request)
        {
            var grade = new Grade
            {
                GradeName = request.GradeName
            };

            _context.Grades.Add(grade);
            await _context.SaveChangesAsync();

            return Ok(new GradeResponseGet
            {
                Id = grade.Id,
                GradeName = grade.GradeName
            });
        }


        // PUT: api/Grade/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, GradeUpdateRequest request)
        {
            var grade = await _context.Grades.FindAsync(id);

            if (grade == null || grade.IsDeleted)
                return NotFound();

            grade.GradeName = request.GradeName;

            await _context.SaveChangesAsync();

            return Ok(new GradeResponseGet
            {
                Id = grade.Id,
                GradeName = grade.GradeName
            });
        }

        // DELETE lógico
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var grade = await _context.Grades.FindAsync(id);

            if (grade == null || grade.IsDeleted)
                return NotFound();

            grade.IsDeleted = true;
            await _context.SaveChangesAsync();

            return Ok("Grade eliminado lógicamente.");
        }
    }
}
