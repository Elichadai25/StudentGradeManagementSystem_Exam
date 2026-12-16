using System.ComponentModel.DataAnnotations;

namespace StudentGradeManagementSystem.Models
{
    public class User
    {
        public int UserID { get; set; }

        [Required]
        public string Username { get; set; } = "";

        [Required]
        [EmailAddress]
        public string Email { get; set; } = "";

        [Required]
        public string Password { get; set; } = "";
    }
}
