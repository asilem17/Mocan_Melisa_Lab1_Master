using Microsoft.AspNetCore.Mvc;
using Mocan_Melisa_Lab1_Master.Models;

namespace Mocan_Melisa_Lab1_Master.Controllers
{
    public class StudentController : Controller
    {
        public IActionResult Info()
        {
            var student = new Student {  Name="Melisa", Age = 22 };

            ViewBag.Message = "Mesaj din controller";
            ViewData["Time"] = DateTime.Now;

            return View(student);
        }
        
    }
}
