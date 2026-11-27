namespace Laboratorio_14_Medrano.Models
{
    public class Enrollment
    {
        public int EnrollmentId { get; set; }
        public DateTime Date { get; set; }
        public bool isActive { get; set; }

        // Foreign Key

        public int StudentID { get; set; }
        public Student Student { get; set; }

        public int CourseID { get; set; }
        public Course Course { get; set; }

    }
}
