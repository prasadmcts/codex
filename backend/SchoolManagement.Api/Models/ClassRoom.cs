namespace SchoolManagement.Api.Models;

public class ClassRoom
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public int GradeLevel { get; set; }
    public required string Subject { get; set; }
    public int TeacherId { get; set; }
    public Teacher? Teacher { get; set; }
    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
}
