namespace StudentGradeManagementSystem.Models
{
    public class StudentResult
    {

        public int StudentID { get; set; }

        public string RegistrationNumber { get; set; } = string.Empty;

        public string StudentName { get; set; } = string.Empty;

        public string SubjectName { get; set; } = string.Empty;

        public string SemesterName { get; set; } = string.Empty;

        public string YearName { get; set; } = string.Empty;

        public decimal CourseworkMark { get; set; }

        public decimal ExamMark { get; set; }

        public decimal TotalMark { get; set; }

        public string Grade { get; set; } = string.Empty;

        public string Remarks { get; set; } = string.Empty;
    }
}
