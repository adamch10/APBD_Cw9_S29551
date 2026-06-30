using Microsoft.AspNetCore.Mvc;
using UniversityTasksDbFirstApi.Data;
using UniversityTasksDbFirstApi.DTOs;
using UniversityTasksDbFirstApi.Models;
using Microsoft.EntityFrameworkCore;

namespace UniversityTasksDbFirstApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SubmissionsController : ControllerBase
    {
        private readonly UniversityTasksDbContext _context;

        public SubmissionsController(UniversityTasksDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> CreateSubmission([FromBody] CreateSubmissionDto dto)
        {
            var student = await _context.Students.FindAsync(dto.StudentId);
            if (student == null || !student.IsActive)
                return BadRequest("Student nie istnieje lub nie jest aktywny.");

            var assignment = await _context.Assignments.FindAsync(dto.AssignmentId);
            if (assignment == null || !assignment.IsPublished)
                return NotFound("Zadanie nie istnieje lub nie jest opublikowane.");

            if (string.IsNullOrWhiteSpace(dto.RepositoryUrl) || !dto.RepositoryUrl.StartsWith("https://"))
                return BadRequest("Nieprawidłowy adres repozytorium.");

            // Sprawdzenie zapisu na kurs (wymagane statusy: Active albo Completed)
            var isEnrolled = await _context.Enrollments
                .AnyAsync(e => e.StudentId == dto.StudentId &&
                               e.CourseId == assignment.CourseId &&
                               (e.Status == "Active" || e.Status == "Completed"));
            if (!isEnrolled) return BadRequest("Student nie jest zapisany na kurs.");

            if (await _context.Submissions.AnyAsync(s => s.StudentId == dto.StudentId && s.AssignmentId == dto.AssignmentId))
                return Conflict("Zadanie zostało już oddane.");

            var submission = new Submission
            {
                AssignmentId = dto.AssignmentId,
                StudentId = dto.StudentId,
                RepositoryUrl = dto.RepositoryUrl,
                Status = assignment.DueDate < DateTime.Now ? "Late" : "Submitted",
                SubmittedAt = DateTime.Now // W modelu to pole nazywa się SubmittedAt
            };

            _context.Submissions.Add(submission);
            await _context.SaveChangesAsync();

            // Po zapisie, EF Core zaktualizuje pole submission.SubmissionId o wygenerowane ID z bazy
            return Ok(submission);
        }

        [HttpPut("{idSubmission}/grade")]
        public async Task<IActionResult> GradeSubmission(int idSubmission, [FromBody] GradeSubmissionDto dto)
        {
            var submission = await _context.Submissions.FindAsync(idSubmission);
            if (submission == null) return NotFound();

            var assignment = await _context.Assignments.FindAsync(submission.AssignmentId);
            if (dto.Score < 0 || dto.Score > assignment.MaxPoints)
                return BadRequest("Nieprawidłowa liczba punktów.");

            submission.Score = dto.Score;
            submission.Feedback = dto.Feedback;
            submission.Status = "Graded";

            await _context.SaveChangesAsync();
            return Ok(submission);
        }

        [HttpDelete("{idSubmission}")]
        public async Task<IActionResult> DeleteSubmission(int idSubmission)
        {
            var submission = await _context.Submissions.FindAsync(idSubmission);
            if (submission == null) return NotFound();

            if (submission.Status == "Graded")
                return BadRequest("Nie można usunąć ocenionego zadania.");

            _context.Submissions.Remove(submission);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
