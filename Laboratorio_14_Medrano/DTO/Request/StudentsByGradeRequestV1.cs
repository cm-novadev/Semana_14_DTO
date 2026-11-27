namespace Laboratorio_14_Medrano.DTO.Request
{
    public class StudentsByGradeRequestV1
    {
        public int IdGrade { get; set; }

        public List<StudentByGradeRequestV1> Students { get; set; }
    }
}