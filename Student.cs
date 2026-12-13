using System.ComponentModel.DataAnnotations;

namespace SmartRouteCampus.Models
{
    public class Student
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Display(Name = "Student Name")] // <-- Capitalized "Name"
        public string Name { get; set; }

        [Required]
        [Display(Name = "Roll Number")]  // <-- Capitalized "Name"
        public string RollNumber { get; set; }

        public string Email { get; set; }
    }
}