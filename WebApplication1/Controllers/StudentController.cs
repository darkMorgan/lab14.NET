using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.models;
using WebApplication1.Requests;
using WebApplication1.Responses;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly SchoolContext _context;

        public StudentController(SchoolContext context)
        {
            _context = context;
        }

        // ============================================================
        // CREATE (Insert)
        // ============================================================
        [HttpPost]
        public async Task<IActionResult> Create(StudentInsertRequest request)
        {
            var student = new Student
            {
                Name = request.Name,
                LastName = request.LastName,
                Email = request.Email,
                GradeId = request.GradeId
            };

            _context.Students.Add(student);
            await _context.SaveChangesAsync();

            return Ok(new StudentResponseGet
            {
                Id = student.Id,
                Name = student.Name,
                LastName = student.LastName
            });
        }

        // ============================================================
        // GET all
        // ============================================================
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _context.Students
                .Where(s => !s.IsDeleted)
                .Select(s => new StudentResponseGet
                {
                    Id = s.Id,
                    Name = s.Name,
                    LastName = s.LastName
                })
                .ToListAsync();

            return Ok(list);
        }

        // ============================================================
        // 1️⃣ ENDPOINT REQUERIDO — Buscar por nombre, apellido o email
        // Orden: DESC por apellido
        // ============================================================
        [HttpGet("search")]
        public async Task<IActionResult> Search(string text)
        {
            var result = await _context.Students
                .Where(s => !s.IsDeleted &&
                            (s.Name.Contains(text) ||
                             s.LastName.Contains(text) ||
                             s.Email.Contains(text)))
                .OrderByDescending(s => s.LastName)
                .Select(s => new StudentResponseGet
                {
                    Id = s.Id,
                    Name = s.Name,
                    LastName = s.LastName
                })
                .ToListAsync();

            return Ok(result);
        }

        // ============================================================
        // 2️⃣ ENDPOINT REQUERIDO — Buscar por nombre + grado
        // Retorna datos de estudiante y grado
        // Orden DESC por nombre del curso
        // ============================================================
        [HttpGet("by-name-grade")]
        public async Task<IActionResult> GetByNameAndGrade(string name, int gradeId)
        {
            var result = await _context.Students
                .Include(s => s.Grade)
                .Include(s => s.Enrollments)
                    .ThenInclude(e => e.Course)
                .Where(s => !s.IsDeleted &&
                            s.Name.Contains(name) &&
                            s.GradeId == gradeId)
                .OrderByDescending(s => s.Enrollments
                                          .Select(e => e.Course.CourseName)
                                          .FirstOrDefault())
                .Select(s => new
                {
                    StudentId = s.Id,
                    s.Name,
                    s.LastName,
                    Grade = s.Grade.GradeName,
                    Courses = s.Enrollments.Select(e => e.Course.CourseName)
                })
                .ToListAsync();

            return Ok(result);
        }

        // ============================================================
        // 3️⃣ ENDPOINT REQUERIDO — Estudiantes matriculados filtrados por CURSO
        // Retorna estudiante, curso, matrícula
        // Orden: curso → apellido
        // ============================================================
        [HttpGet("enrolled-by-course")]
        public async Task<IActionResult> EnrolledByCourse(string courseName)
        {
            var result = await _context.Enrollments
                .Include(e => e.Student)
                .Include(e => e.Course)
                .Where(e => e.Course.CourseName.Contains(courseName))
                .OrderBy(e => e.Course.CourseName)
                .ThenBy(e => e.Student.LastName)
                .Select(e => new
                {
                    Student = new
                    {
                        e.Student.Id,
                        e.Student.Name,
                        e.Student.LastName,
                        e.Student.Email
                    },
                    Course = e.Course.CourseName,
                    EnrollmentDate = e.EnrollmentDate
                })
                .ToListAsync();

            return Ok(result);
        }

        // ============================================================
        // 4️⃣ ENDPOINT REQUERIDO — Estudiantes matriculados filtrados por GRADO
        // Retorna estudiante, curso, matrícula
        // Orden: curso → apellido
        // ============================================================
        [HttpGet("enrolled-by-grade")]
        public async Task<IActionResult> EnrolledByGrade(int gradeId)
        {
            var result = await _context.Enrollments
                .Include(e => e.Student)
                    .ThenInclude(s => s.Grade)
                .Include(e => e.Course)
                .Where(e => e.Student.GradeId == gradeId)
                .OrderBy(e => e.Course.CourseName)
                .ThenBy(e => e.Student.LastName)
                .Select(e => new
                {
                    Student = new
                    {
                        e.Student.Id,
                        e.Student.Name,
                        e.Student.LastName,
                        e.Student.Email,
                        Grade = e.Student.Grade.GradeName
                    },
                    Course = e.Course.CourseName,
                    EnrollmentDate = e.EnrollmentDate
                })
                .ToListAsync();

            return Ok(result);
        }
    }
}
