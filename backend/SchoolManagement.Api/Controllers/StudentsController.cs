using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SchoolManagement.Api.Data;
using SchoolManagement.Api.DTOs;
using SchoolManagement.Api.Models;

namespace SchoolManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentsController(SchoolDbContext dbContext) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var students = await dbContext.Students
            .AsNoTracking()
            .OrderBy(s => s.GradeLevel)
            .ThenBy(s => s.FullName)
            .ToListAsync();

        return Ok(students);
    }

    [HttpPost]
    public async Task<IActionResult> Create(StudentCreateDto input)
    {
        if (input.GradeLevel is < 1 or > 10)
        {
            return BadRequest("Grade level should be between 1 and 10.");
        }

        var student = new Student
        {
            AdmissionNumber = input.AdmissionNumber,
            FullName = input.FullName,
            GradeLevel = input.GradeLevel,
            DateOfBirth = input.DateOfBirth
        };

        dbContext.Students.Add(student);
        await dbContext.SaveChangesAsync();
        return CreatedAtAction(nameof(GetAll), new { id = student.Id }, student);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, StudentUpdateDto input)
    {
        var student = await dbContext.Students.FindAsync(id);
        if (student is null)
        {
            return NotFound();
        }

        if (input.GradeLevel is < 1 or > 10)
        {
            return BadRequest("Grade level should be between 1 and 10.");
        }

        student.FullName = input.FullName;
        student.GradeLevel = input.GradeLevel;
        student.DateOfBirth = input.DateOfBirth;

        await dbContext.SaveChangesAsync();
        return Ok(student);
    }
}
