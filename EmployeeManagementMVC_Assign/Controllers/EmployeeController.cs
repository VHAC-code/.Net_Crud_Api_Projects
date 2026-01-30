using EmployeeManagementMVC.Models;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagementMVC_Assign.Controllers
{
    public class EmployeeController : Controller
    {
        static List<Employee> employees = new List<Employee>();


        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        //[HttpPost]
        //public IActionResult Create(Employee employee)
        //{
        //    // 🔴 Duplicate ID check
        //    bool idExists = employees.Any(e => e.Id == employee.Id);

        //    if (idExists)
        //    {
        //        ViewBag.Error = "Employee ID already exists. Please use a different ID.";
        //        return View(employee);
        //    }

        //    employees.Add(employee);

        //    return RedirectToAction("Index");
        //}

        [HttpPost]
        public IActionResult Create(Employee employee)
        {
            if (!ModelState.IsValid)
            {
                return View(employee);
            }

            bool idExists = employees.Any(e => e.Id == employee.Id);
            if (idExists)
            {
                ModelState.AddModelError("Id", "Employee ID already exists");
                return View(employee);
            }

            employees.Add(employee);
            return RedirectToAction("Index");
        }


        public IActionResult Index()
        {
            return View(employees);
        }


        [HttpGet]
        public IActionResult Edit(int id)
        {
            var employee = employees.FirstOrDefault(e => e.Id == id);

            if (employee == null)
            {
                return NotFound();
            }

            return View(employee);
        }


        [HttpPost]
        public IActionResult Edit(Employee employee)
        {
            if (!ModelState.IsValid)
            {
                return View(employee);
            }

            var existing = employees.FirstOrDefault(e => e.Id == employee.Id);

            if (existing == null)
            {
                return NotFound();
            }

            existing.Name = employee.Name;
            existing.DateOfBirth = employee.DateOfBirth;
            existing.DateOfJoining = employee.DateOfJoining;
            existing.Salary = employee.Salary;
            existing.Department = employee.Department;
            existing.Password = employee.Password;

            return RedirectToAction("Index");
        }


        [HttpGet]
        public IActionResult Delete(int id)
        {
            var employee = employees.FirstOrDefault(e => e.Id == id);

            if (employee == null)
            {
                return NotFound();
            }

            employees.Remove(employee);
            return RedirectToAction("Index");
        }


    }
}
