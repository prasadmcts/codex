namespace SchoolManagement.Api.Models;

public class Teacher
{
    public int Id { get; set; }
    public required string EmployeeCode { get; set; }
    public required string FullName { get; set; }
    public required string SubjectSpecialization { get; set; }
    public ICollection<ClassRoom> ClassRooms { get; set; } = new List<ClassRoom>();
}
