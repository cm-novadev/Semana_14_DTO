using Laboratorio_14_Medrano.DTO.Request;
using Laboratorio_14_Medrano.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Laboratorio_14_Medrano.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class CourseController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CourseController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 1. Insertar Curso
        [HttpPost]
        public IActionResult Insert(CourseRequestV1 request)
        {
            Course model = new Course
            {
                Name = request.Name,
                Credit = request.Credit,
                isActive = true
            };

            _context.Courses.Add(model);
            _context.SaveChanges();

            return Ok("Curso registrado correctamente");
        }

        // 2. Eliminar Curso
        [HttpDelete]
        public IActionResult Delete(DeleteRequestV1 request)
        {
            var course = _context.Courses
                .FirstOrDefault(x => x.CourseID == request.Id &&
                                     x.isActive == true);

            if (course == null)
                return NotFound("Curso no encontrado");

            // Eliminacion logica
            course.isActive = false;

            _context.SaveChanges();

            return Ok("Curso eliminado correctamente");
        }

        // 9. Eliminar Lista de Cursos
        [HttpDelete]
        public IActionResult DeleteAll(
            List<CourseListRequestV1> request)
        {
            if (request.Count == 0)
                return BadRequest("La lista esta vacia");

            var ids = request
                .Select(x => x.CourseID)
                .Distinct()
                .ToList();

            var courses = _context.Courses
                .Where(x => ids.Contains(x.CourseID) &&
                            x.isActive == true)
                .ToList();

            if (courses.Count != ids.Count)
                return NotFound("Uno o mas cursos no existen o estan inactivos");

            foreach (var course in courses)
            {
                course.isActive = false;
            }

            _context.SaveChanges();

            return Ok("Cursos eliminados correctamente");
        }
    }
}
