using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UniversityApi.Data;
using UniversityApi.DTOs;
using UniversityApi.Models;

namespace UniversityApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class StudentsController : ControllerBase
{
    private readonly AppDbContext _context;

    public StudentsController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/students
    [HttpGet]
    public async Task<ActionResult<IEnumerable<StudentDto>>> GetAllStudents()
    {
        var students = await _context.Students
            .Select(s => new StudentDto
            {
                Id = s.Id,
                Name = s.Name
            }).ToListAsync();

        return Ok(students);
    }

    // GET: api/students/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<StudentDto>> GetStudentById(int id)
    {
        var student = await _context.Students.FindAsync(id);
        if (student == null) return NotFound();

        return Ok(new StudentDto
        {
            Id = student.Id,
            Name = student.Name
        });
    }

    // GET: api/students/{id}/courses
    [HttpGet("{id}/courses")]
    public async Task<ActionResult<StudentWithCoursesDto>> GetStudentWithCourses(int id)
    {
        var student = await _context.Students
            .Include(s => s.Courses)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (student == null) return NotFound();

        return Ok(new StudentWithCoursesDto
        {
            Id = student.Id,
            Name = student.Name,
            Courses = student.Courses.Select(c => new CourseReadDto
            {
                Id = c.Id,
                Title = c.Title,
                Description = c.Description
            }).ToList()
        });
    }

    // POST: api/students
    [HttpPost]
    public async Task<ActionResult<StudentDto>> CreateStudent(StudentDto dto)
    {
        var student = new Student
        {
            Name = dto.Name
        };

        _context.Students.Add(student);
        await _context.SaveChangesAsync();

        var readDto = new StudentDto
        {
            Id = student.Id,
            Name = student.Name
        };

        return CreatedAtAction(nameof(GetStudentById), new { id = student.Id }, readDto);
    }

    // PUT: api/students/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateStudent(int id, StudentDto dto)
    {
        var student = await _context.Students.FindAsync(id);
        if (student == null) return NotFound();

        student.Name = dto.Name;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    // DELETE: api/students/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteStudent(int id)
    {
        var student = await _context.Students.FindAsync(id);
        if (student == null) return NotFound();

        _context.Students.Remove(student);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}