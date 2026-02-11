namespace SchoolManagement.Api.DTOs;

public record EnrollmentCreateDto(int StudentId, int ClassRoomId);
public record GradeCreateDto(int EnrollmentId, decimal Score, string Term);
