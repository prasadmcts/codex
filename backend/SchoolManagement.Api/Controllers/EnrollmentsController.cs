using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SchoolManagement.Api.Data;
using SchoolManagement.Api.DTOs;
using SchoolManagement.Api.Models;

namespace SchoolManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EnrollmentsController(SchoolDbContext dbContext) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var enrollments = await dbContext.Enrollments
            .AsNoTracking()
            .Include(e => e.Student)
            .Include(e => e.ClassRoom)
            .ThenInclude(c => c!.Teacher)
            .OrderByDescending(e => e.EnrolledOn)
            .ToListAsync();

        return Ok(enrollments.Select(e => new
        {
            e.Id,
            StudentName = e.Student?.FullName,
            AdmissionNumber = e.Student?.AdmissionNumber,
            Grade = e.Student?.GradeLevel,
            ClassName = e.ClassRoom?.Name,
            Subject = e.ClassRoom?.Subject,
            Teacher = e.ClassRoom?.Teacher?.FullName,
            e.EnrolledOn
        }));
    }

    [HttpPost]
    public async Task<IActionResult> Enroll(EnrollmentCreateDto input)
    {
        var student = await dbContext.Students.FindAsync(input.StudentId);
        var classRoom = await dbContext.ClassRooms.FindAsync(input.ClassRoomId);

        if (student is null || classRoom is null)
        {
            return BadRequest("Student or classroom not found.");
        }

        if (student.GradeLevel != classRoom.GradeLevel)
        {
            return BadRequest("Student and classroom grades must match.");
        }

        var enrollment = new Enrollment
        {
            StudentId = input.StudentId,
            ClassRoomId = input.ClassRoomId,
            EnrolledOn = DateTime.UtcNow
        };

        dbContext.Enrollments.Add(enrollment);
        await dbContext.SaveChangesAsync();
        return Ok(enrollment);
    }

    [HttpPost("grades")]
    public async Task<IActionResult> AddGrade(GradeCreateDto input)
    {
        var enrollmentExists = await dbContext.Enrollments.AnyAsync(e => e.Id == input.EnrollmentId);
        if (!enrollmentExists)
        {
            return BadRequest("Enrollment not found.");
        }

        if (input.Score is < 0 or > 100)
        {
            return BadRequest("Score must be between 0 and 100.");
        }

        var gradeRecord = new GradeRecord
        {
            EnrollmentId = input.EnrollmentId,
            Score = input.Score,
            Term = input.Term,
            RecordedOn = DateTime.UtcNow
        };

        dbContext.GradeRecords.Add(gradeRecord);
        await dbContext.SaveChangesAsync();
        return Ok(gradeRecord);
    }
}
