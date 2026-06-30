using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UniversityTasksDbFirstApi.Data;
using UniversityTasksDbFirstApi.DTOs;
using UniversityTasksDbFirstApi.Models;

namespace UniversityTasksDbFirstApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CoursesController : ControllerBase
    {
        private readonly UniversityTasksDbContext _context;

        public CoursesController(UniversityTasksDbContext context)
        {
            _context = context;
        }

        // GET: api/courses?activeOnly=true
        [HttpGet]
        public async Task<IActionResult> GetCourses([FromQuery] bool activeOnly = true)
        {
            var query = _context.Courses.AsNoTracking();

            if (activeOnly)
            {
                query = query.Where(c => c.IsActive);
            }

            var courses = await query
                .Select(c => new CourseDto
                {
                    IdCourse = c.CourseId,
                    Code = c.Code,
                    Name = c.Name,
                    Ects = c.Credits, // Mapowanie Credits (Model) -> Ects (DTO)
                    AssignmentsCount = c.Assignments.Count
                })
                .ToListAsync();

            return Ok(courses);
        }

        // GET: api/courses/{idCourse}/assignments?publishedOnly=true
        [HttpGet("{idCourse}/assignments")]
        public async Task<IActionResult> GetCourseAssignments(int idCourse, [FromQuery] bool publishedOnly = true)
        {
            if (!await _context.Courses.AnyAsync(c => c.CourseId == idCourse))
                return NotFound($"Kurs o ID {idCourse} nie istnieje.");

            var assignments = await _context.Assignments
                .AsNoTracking()
                .Where(a => a.CourseId == idCourse)
                .Where(a => !publishedOnly || a.IsPublished)
                .Select(a => new AssignmentDto
                {
                    IdAssignment = a.AssignmentId,
                    Title = a.Title,
                    DueDate = a.DueDate,
                    MaxPoints = a.MaxPoints,
                    IsPublished = a.IsPublished,
                    SubmissionsCount = a.Submissions.Count
                })
                .ToListAsync();

            return Ok(assignments);
        }
    }
}
