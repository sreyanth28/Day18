using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace Employee_Feedback.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ILogger<IndexModel> _logger;

        // Here I will create properties for Employee Feedback Portal

        // One-way data binding (Displaying only)
        public string EmployeeName { get; set; }

        // Two-way data binding
        [BindProperty] // This helps us in implementing 2-way data binding
        [Required(ErrorMessage = "Feedback is required...!!!")]
        public string Feedback { get; set; }

        public string Message { get; set; }

        public IndexModel(ILogger<IndexModel> logger)
        {
            _logger = logger;
        }

        public void OnGet()
        {
            EmployeeName = "Sreyanth";
        }

        public void OnPost()
        {
            // Checking if model is valid
            if (!ModelState.IsValid)
            {
                return;
            }

            Message = "Thank you for your feedback ..!!";
        }
    }
}