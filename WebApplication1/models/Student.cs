using System.Diagnostics;

namespace WebApplication1.models
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }

        public int GradeId { get; set; }
        public Grade Grade { get; set; }

        public bool IsDeleted { get; set; } = false;

        public ICollection<Enrollment> Enrollments { get; set; }
    }
}
