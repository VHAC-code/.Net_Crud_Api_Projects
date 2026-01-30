using System.Diagnostics;
using LearnGp.Models;
using Microsoft.AspNetCore.Mvc;
using FirstMvcApp.Models;


namespace LearnGp.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            //ViewBag.Name = "Vachas";
            //ViewBag.Age = 23;
            //ViewBag.City = "Lucknow";
            //ViewBag.Skills = new List<string>
            //{
            //                    "C#",
            //                     "ASP.NET Core",
            //                    "SQL",
            //                      "Angular"
            //                     };

            //ViewData["Name"] = "Vachas";
            //ViewData["City"] = "Delhi";

            Student s = new Student();
            s.Name = "Vachas";
            s.Age = 23;
            s.Email = "vachas@email.com";
            s.Course = "ASP.NET Core MVC";

            return View(s);
        }


       

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
