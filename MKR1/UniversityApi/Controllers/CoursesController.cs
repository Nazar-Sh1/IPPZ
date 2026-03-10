using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UniversityApi.Data;
using UniversityApi.DTOs;
using UniversityApi.Models;

namespace UniversityApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CoursesController : ControllerBase
{
    private readonly AppDbContext _context;

    public CoursesController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/courses
    [HttpGet]
    public async Task<ActionResult<IEnumerable<CourseReadDto>>> GetAllCourses()
    {
        var courses = await _context.Courses
            .Select(c => new CourseReadDto
            {
                Id = c.Id,
                Title = c.Title,
                Description = c.Description
            }).ToListAsync();

        return Ok(courses);
    }

    // GET: api/courses/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<CourseReadDto>> GetCourseById(int id)
    {
        var course = await _context.Courses.FindAsync(id);
        if (course == null) return NotFound();

        return Ok(new CourseReadDto
        {
            Id = course.Id,
            Title = course.Title,
            Description = course.Description
        });
    }

    // GET: api/courses/{id}/students
    [HttpGet("{id}/students")]
    public async Task<ActionResult<CourseWithStudentsDto>> GetCourseWithStudents(int id)
    {
        var course = await _context.Courses
            .Include(c => c.Students)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (course == null) return NotFound();

        return Ok(new CourseWithStudentsDto
        {
            Id = course.Id,
            Title = course.Title,
            Description = course.Description,
            Students = course.Students.Select(s => new StudentDto
            {
                Id = s.Id,
                Name = s.Name
            }).ToList()
        });
    }

    // POST: api/courses
    [HttpPost]
    public async Task<ActionResult<CourseReadDto>> CreateCourse(CourseCreateDto dto)
    {
        var course = new Course
        {
            Title = dto.Title,
            Description = dto.Description
        };

        _context.Courses.Add(course);
        await _context.SaveChangesAsync();

        var readDto = new CourseReadDto
        {
            Id = course.Id,
            Title = course.Title,
            Description = course.Description
        };

        return CreatedAtAction(nameof(GetCourseById), new { id = course.Id }, readDto);
    }

    // PUT: api/courses/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateCourse(int id, CourseCreateDto dto)
    {
        var course = await _context.Courses.FindAsync(id);
        if (course == null) return NotFound();

        course.Title = dto.Title;
        course.Description = dto.Description;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    // DELETE: api/courses/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCourse(int id)
    {
        var course = await _context.Courses.FindAsync(id);
        if (course == null) return NotFound();

        _context.Courses.Remove(course);
        await _context.SaveChangesAsync();
        return NoContent();
    }

    // POST: api/courses/{courseId}/students/{studentId}
    [HttpPost("{courseId}/students/{studentId}")]
    public async Task<IActionResult> EnrollStudent(int courseId, int studentId)
    {
        var course = await _context.Courses.Include(c => c.Students).FirstOrDefaultAsync(c => c.Id == courseId);
        if (course == null) return NotFound("Course not found");

        var student = await _context.Students.FindAsync(studentId);
        if (student == null) return NotFound("Student not found");

        if (course.Students.Contains(student)) return BadRequest("Student already enrolled");

        course.Students.Add(student);
        await _context.SaveChangesAsync();
        return NoContent();
    }

    // DELETE: api/courses/{courseId}/students/{studentId}
    [HttpDelete("{courseId}/students/{studentId}")]
    public async Task<IActionResult> UnenrollStudent(int courseId, int studentId)
    {
        var course = await _context.Courses.Include(c => c.Students).FirstOrDefaultAsync(c => c.Id == courseId);
        if (course == null) return NotFound("Course not found");

        var student = course.Students.FirstOrDefault(s => s.Id == studentId);
        if (student == null) return NotFound("Student not enrolled in this course");

        course.Students.Remove(student);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}