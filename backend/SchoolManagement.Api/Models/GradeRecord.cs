namespace SchoolManagement.Api.Models;

public class GradeRecord
{
    public int Id { get; set; }
    public int EnrollmentId { get; set; }
    public Enrollment? Enrollment { get; set; }
    public decimal Score { get; set; }
    public required string Term { get; set; }
    public DateTime RecordedOn { get; set; }
}
