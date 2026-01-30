using FirstMvcApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace LearnGp.Controllers
    
{
    public class StudentController : Controller
    {
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        //[HttpPost]
        //public IActionResult Create(Student student)
        //{
        //    return View("Result", student);
        //}

        static List<Student> students = new List<Student>();
        static int nextId = 1;

        [HttpPost]
        public IActionResult Create(Student student)
        {
            student.Id = nextId++;
            students.Add(student);

            return RedirectToAction("Index");
        }

        public IActionResult Index()
        {
            return View(students);
        }


        [HttpGet]
        public IActionResult Edit(int id)
        {
            var student = students.FirstOrDefault(s => s.Id == id);
            return View(student);
        }

        [HttpPost]
        public IActionResult Edit(Student student)
        {
            var existing = students.FirstOrDefault(s => s.Id == student.Id);

            existing.Name = student.Name;
            existing.Age = student.Age;
            existing.Email = student.Email;
            existing.Course = student.Course;

            return RedirectToAction("Index");
        }



    }
}