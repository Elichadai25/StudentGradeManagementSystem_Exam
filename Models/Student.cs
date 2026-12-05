using System.ComponentModel.DataAnnotations;

namespace StudentGradeManagementSystem.Models
{
    public class Student
    {
        public int StudentID { get; set; }

        [Required(ErrorMessage = "Registration number is required.")]
        [StringLength(30)]
        public string RegistrationNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "First name is required.")]
        [StringLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Last name is required.")]
        [StringLength(50)]
        public string LastName { get; set; } = string.Empty;

        public string? Gender { get; set; }

        [EmailAddress(ErrorMessage = "Enter a valid email address.")]
        [StringLength(100)]
        public string? Email { get; set; }

        [StringLength(20)]
        public string? Phone { get; set; }
    }
}
