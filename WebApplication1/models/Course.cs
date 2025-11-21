namespace WebApplication1.models
{
    public class Course
    {
        public int Id { get; set; }
        public string CourseName { get; set; }

        public bool IsDeleted { get; set; } = false;

        public ICollection<Enrollment> Enrollments { get; set; }
    }
}
