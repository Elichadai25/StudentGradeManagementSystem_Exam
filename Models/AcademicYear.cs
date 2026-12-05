using System.ComponentModel.DataAnnotations;

namespace StudentGradeManagementSystem.Models
{
    public class AcademicYear
    {
        public int AcademicYearID { get; set; }

        [Required(ErrorMessage = "Year name is required.")]
        [StringLength(20)]
        public string YearName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Start date is required.")]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }

        [Required(ErrorMessage = "End date is required.")]
        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; }
    }
}
