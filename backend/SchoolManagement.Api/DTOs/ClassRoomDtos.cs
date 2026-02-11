namespace SchoolManagement.Api.DTOs;

public record ClassRoomCreateDto(string Name, int GradeLevel, string Subject, int TeacherId);
