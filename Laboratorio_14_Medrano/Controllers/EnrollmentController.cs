using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Laboratorio_14_Medrano.DTO.Request;
using Laboratorio_14_Medrano.Models;

namespace Laboratorio_14_Medrano.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class EnrollmentController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public EnrollmentController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 10. Matricular
        [HttpPost]
        public IActionResult Enroll(EnrollmentRequestV1 request)
        {
            var student = _context.Students
                .FirstOrDefault(x => x.StudentID == request.IdStudent &&
                                     x.isActive == true);

            if (student == null)
                return NotFound("Estudiante no encontrado");

            if (request.Courses == null ||
                request.Courses.Count == 0)
                return BadRequest("La lista de cursos esta vacia");

            var ids = request.Courses
                .Select(x => x.CourseID)
                .Distinct()
                .ToList();

            var courses = _context.Courses
                .Where(x => ids.Contains(x.CourseID) &&
                            x.isActive == true)
                .ToList();

            if (courses.Count != ids.Count)
                return NotFound("Uno o mas cursos no existen o estan inactivos");

            var existing = _context.Enrollments
                .Any(x => x.StudentID == request.IdStudent &&
                          ids.Contains(x.CourseID) &&
                          x.isActive == true);

            if (existing)
                return BadRequest("El estudiante ya esta matriculado en uno de los cursos");

            List<Enrollment> model = courses
                .Select(x => new Enrollment
                {
                    StudentID = request.IdStudent,
                    CourseID = x.CourseID,
                    Date = DateTime.Now,
                    isActive = true

                }).ToList();

            _context.Enrollments.AddRange(model);
            _context.SaveChanges();

            return Ok("Matricula realizada correctamente");
        }
    }
}