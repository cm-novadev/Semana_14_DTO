using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Laboratorio_14_Medrano.DTO.Request;
using Laboratorio_14_Medrano.Models;

namespace Laboratorio_14_Medrano.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class GradeController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public GradeController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 3. Insertar Grado
        [HttpPost]
        public IActionResult Insert(GradeRequestV1 request)
        {
            Grade model = new Grade
            {
                Name = request.Name,
                Description = request.Description,
                isActive = true
            };

            _context.Grades.Add(model);
            _context.SaveChanges();

            return Ok("Grado registrado correctamente");
        }

        // 4. Eliminar Grado
        [HttpDelete]
        public IActionResult Delete(DeleteRequestV1 request)
        {
            var grade = _context.Grades
                .FirstOrDefault(x => x.GradeId == request.Id &&
                                     x.isActive == true);

            if (grade == null)
                return NotFound("Grado no encontrado");

            // Eliminacion logica
            grade.isActive = false;

            _context.SaveChanges();

            return Ok("Grado eliminado correctamente");
        }
    }
}
