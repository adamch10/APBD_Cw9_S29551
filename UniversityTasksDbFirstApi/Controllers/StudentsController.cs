using Microsoft.AspNetCore.Mvc;
using UniversityTasksDbFirstApi.Data;
using UniversityTasksDbFirstApi.DTOs;
using Microsoft.EntityFrameworkCore;

namespace UniversityTasksDbFirstApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly UniversityTasksDbContext _context;

        public StudentsController(UniversityTasksDbContext context)
        {
            _context = context;
        }

        // GET: api/students/{idStudent}/dashboard
        [HttpGet("{idStudent}/dashboard")]
        public async Task<IActionResult> GetStudentDashboard(int idStudent)
        {
            var studentDashboard = await _context.Students
                .AsNoTracking()
                .Where(s => s.StudentId == idStudent)
                .Select(s => new StudentDashboardDto
                {
                    IdStudent = s.StudentId,
                    IndexNumber = s.IndexNumber,
                    FullName = s.FirstName + " " + s.LastName,
                    Status = s.IsActive ? "Active" : "Inactive", // Zamiana boola na string w locie
                    EnrolledCourses = s.Enrollments
                        .Select(e => e.Course.Name) // Nawigacja przez Course
                        .ToList(),
                    Submissions = s.Submissions.Select(sub => new SubmissionDto
                    {
                        IdSubmission = sub.SubmissionId,
                        AssignmentTitle = sub.Assignment.Title, // Nawigacja przez Assignment
                        StudentFullName = s.FirstName + " " + s.LastName,
                        RepositoryUrl = sub.RepositoryUrl,
                        Status = sub.Status,
                        Score = sub.Score,
                        Feedback = sub.Feedback
                    }).ToList()
                })
                .FirstOrDefaultAsync();

            if (studentDashboard == null)
                return NotFound($"Student o ID {idStudent} nie istnieje.");

            return Ok(studentDashboard);
        }
    }
}
