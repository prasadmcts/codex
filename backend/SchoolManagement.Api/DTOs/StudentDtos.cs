namespace SchoolManagement.Api.DTOs;

public record StudentCreateDto(string AdmissionNumber, string FullName, int GradeLevel, DateTime DateOfBirth);
public record StudentUpdateDto(string FullName, int GradeLevel, DateTime DateOfBirth);
