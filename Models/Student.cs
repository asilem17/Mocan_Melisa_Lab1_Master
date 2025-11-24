using Microsoft.AspNetCore.Mvc;

namespace Mocan_Melisa_Lab1_Master.Models
{
    public class Student : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public string Name { get; set; }
        public int Age { get; set; }
    }
}
