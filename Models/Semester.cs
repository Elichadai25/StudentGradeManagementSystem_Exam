using System.ComponentModel.DataAnnotations;

namespace StudentGradeManagementSystem.Models
{
    public class Semester
    {
        public int SemesterID { get; set; }

        [Required(ErrorMessage = "Semester name is required.")]
        [StringLength(30)]
        public string SemesterName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Academic year is required.")]
        public int AcademicYearID { get; set; }

        [Required(ErrorMessage = "Start date is required.")]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }

        [Required(ErrorMessage = "End date is required.")]
        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; }

        // Display the academic year name
        public string? YearName { get; set; }
    }
}
