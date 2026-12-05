using System.ComponentModel.DataAnnotations;


namespace StudentGradeManagementSystem.Models
{
    public class Subject
    {
        public int SubjectID { get; set; }

        [Required(ErrorMessage = "Subject code is required.")]
        [StringLength(20)]
        public string SubjectCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Subject name is required.")]
        [StringLength(100)]
        public string SubjectName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Credits are required.")]
        [Range(1, 10, ErrorMessage = "Credits must be between 1 and 10.")]
        public int Credits { get; set; }
    }
}
