using Microsoft.AspNetCore.Mvc;
using Student_MVC.Models;

namespace Student_MVC.Controllers
{
    public class Student_MVC : Controller
    {
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(Student student)
        {
            if (!ModelState.IsValid)
            {
                return View(student);
            }

            ViewBag.Message = "Course Registration Successful...!!";

            return View();
        }
    }
}