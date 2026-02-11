namespace SchoolManagement.Api.Models;

public class Student
{
    public int Id { get; set; }
    public required string AdmissionNumber { get; set; }
    public required string FullName { get; set; }
    public int GradeLevel { get; set; }
    public DateTime DateOfBirth { get; set; }
    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
}
