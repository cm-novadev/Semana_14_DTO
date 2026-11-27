namespace Laboratorio_14_Medrano.DTO.Request
{
    public class EnrollmentRequestV1
    {
        public int IdStudent { get; set; }

        public List<CourseListRequestV1> Courses { get; set; }
    }
}