using System.ComponentModel.DataAnnotations;

namespace Student_MVC.Models
{
    // This is my model class with fields where validation
    // will be implemented using Data Annotations

    public class Student
    {
        [Required(ErrorMessage = "Name is required..!!")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Email is required..!!")]
        [EmailAddress(ErrorMessage = "Enter a valid email address")]
        public string Email { get; set; }

        [Range(18, 60, ErrorMessage = "Age must be between 18 to 60")]
        public int Age { get; set; }
    }
}


