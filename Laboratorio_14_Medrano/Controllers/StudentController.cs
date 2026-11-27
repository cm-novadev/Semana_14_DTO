using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Laboratorio_14_Medrano.DTO.Request;
using Laboratorio_14_Medrano.Models;

namespace Laboratorio_14_Medrano.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public StudentController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 5. Insertar Estudiante
        [HttpPost]
        public IActionResult Insert(StudentRequestV1 request)
        {
            var grade = _context.Grades
                .FirstOrDefault(x => x.GradeId == request.Grade &&
                                     x.isActive == true);

            if (grade == null)
                return NotFound("Grado no encontrado");

            Student model = new Student
            {
                GradeID = request.Grade,
                FirstName = request.FirstName,
                LastName = request.LastName,
                Phone = request.Phone,
                Email = request.Email,
                isActive = true
            };

            _context.Students.Add(model);
            _context.SaveChanges();

            return Ok("Estudiante registrado correctamente");
        }

        // 6. Actualizar Datos Contacto
        [HttpPut]
        public IActionResult UpdateContact(
            StudentContactRequestV1 request)
        {
            var student = _context.Students
                .FirstOrDefault(x => x.StudentID == request.Id &&
                                     x.isActive == true);

            if (student == null)
                return NotFound("Estudiante no encontrado");

            student.Phone = request.Phone;
            student.Email = request.Email;

            _context.SaveChanges();

            return Ok("Datos de contacto actualizados");
        }

        // 7. Actualizar Datos Personales
        [HttpPut]
        public IActionResult UpdatePersonal(
            StudentPersonalRequestV1 request)
        {
            var student = _context.Students
                .FirstOrDefault(x => x.StudentID == request.Id &&
                                     x.isActive == true);

            if (student == null)
                return NotFound("Estudiante no encontrado");

            student.FirstName = request.FirstName;
            student.LastName = request.LastName;

            _context.SaveChanges();

            return Ok("Datos personales actualizados");
        }

        // 8. Insertar Lista de Estudiantes por Grado
        [HttpPost]
        public IActionResult InsertAllByGrade(
            StudentsByGradeRequestV1 request)
        {
            var grade = _context.Grades
                .FirstOrDefault(x => x.GradeId == request.IdGrade &&
                                     x.isActive == true);

            if (grade == null)
                return NotFound("Grado no encontrado");

            if (request.Students == null ||
                request.Students.Count == 0)
                return BadRequest("La lista esta vacia");

            List<Student> model = request.Students
                .Select(x => new Student
                {
                    GradeID = request.IdGrade,
                    FirstName = x.FirstName,
                    LastName = x.LastName,
                    Phone = x.Phone,
                    Email = x.Email,
                    isActive = true

                }).ToList();

            _context.Students.AddRange(model);
            _context.SaveChanges();

            return Ok("Estudiantes registrados correctamente");
        }
    }
}