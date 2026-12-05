using System.ComponentModel.DataAnnotations;

namespace StudentGradeManagementSystem.Models
{
    public class Mark
    {
        public int MarkID { get; set; }

        [Required(ErrorMessage = "Please select a student.")]
        public int StudentID { get; set; }

        [Required(ErrorMessage = "Please select a subject.")]
        public int SubjectID { get; set; }

        [Required(ErrorMessage = "Please select a semester.")]
        public int SemesterID { get; set; }

        [Required(ErrorMessage = "Coursework mark is required.")]
        [Range(0, 40, ErrorMessage = "Coursework mark must be between 0 and 40.")]
        public decimal CourseworkMark { get; set; }

        [Required(ErrorMessage = "Exam mark is required.")]
        [Range(0, 60, ErrorMessage = "Exam mark must be between 0 and 60.")]
        public decimal ExamMark { get; set; }

        // Calculated total mark out of 100
        public decimal TotalMark => CourseworkMark + ExamMark;

        // Display names
        public string? StudentName { get; set; }
        public string? RegistrationNumber { get; set; }
        public string? SubjectName { get; set; }
        public string? SemesterName { get; set; }
        public string? YearName { get; set; }
    }
}
