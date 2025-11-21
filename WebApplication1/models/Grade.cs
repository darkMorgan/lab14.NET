namespace WebApplication1.models
{
    public class Grade
    {
        public int Id { get; set; }
        public string GradeName { get; set; }

        public bool IsDeleted { get; set; } = false;

        public ICollection<Student> Students { get; set; }
    }
}
