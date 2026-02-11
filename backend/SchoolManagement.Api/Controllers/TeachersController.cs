using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SchoolManagement.Api.Data;
using SchoolManagement.Api.DTOs;
using SchoolManagement.Api.Models;

namespace SchoolManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TeachersController(SchoolDbContext dbContext) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var teachers = await dbContext.Teachers.AsNoTracking().OrderBy(t => t.FullName).ToListAsync();
        return Ok(teachers);
    }

    [HttpPost]
    public async Task<IActionResult> Create(TeacherCreateDto input)
    {
        var teacher = new Teacher
        {
            EmployeeCode = input.EmployeeCode,
            FullName = input.FullName,
            SubjectSpecialization = input.SubjectSpecialization
        };

        dbContext.Teachers.Add(teacher);
        await dbContext.SaveChangesAsync();
        return CreatedAtAction(nameof(GetAll), new { id = teacher.Id }, teacher);
    }
}
