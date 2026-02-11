using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SchoolManagement.Api.Data;
using SchoolManagement.Api.DTOs;
using SchoolManagement.Api.Models;

namespace SchoolManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClassRoomsController(SchoolDbContext dbContext) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var classes = await dbContext.ClassRooms
            .AsNoTracking()
            .Include(c => c.Teacher)
            .OrderBy(c => c.GradeLevel)
            .ToListAsync();

        return Ok(classes.Select(c => new
        {
            c.Id,
            c.Name,
            c.GradeLevel,
            c.Subject,
            Teacher = c.Teacher == null ? null : c.Teacher.FullName
        }));
    }

    [HttpPost]
    public async Task<IActionResult> Create(ClassRoomCreateDto input)
    {
        if (input.GradeLevel is < 1 or > 10)
        {
            return BadRequest("Grade level should be between 1 and 10.");
        }

        var teacherExists = await dbContext.Teachers.AnyAsync(t => t.Id == input.TeacherId);
        if (!teacherExists)
        {
            return BadRequest("Teacher does not exist.");
        }

        var classRoom = new ClassRoom
        {
            Name = input.Name,
            GradeLevel = input.GradeLevel,
            Subject = input.Subject,
            TeacherId = input.TeacherId
        };

        dbContext.ClassRooms.Add(classRoom);
        await dbContext.SaveChangesAsync();
        return CreatedAtAction(nameof(GetAll), new { id = classRoom.Id }, classRoom);
    }
}
