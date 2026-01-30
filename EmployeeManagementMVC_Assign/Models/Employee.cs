//namespace EmployeeManagementMVC.Models
//{
//    public class Employee
//    {
//        public int Id { get; set; }

//        public string Name { get; set; }

//        public DateTime DateOfBirth { get; set; }

//        public DateTime DateOfJoining { get; set; }

//        public decimal? Salary { get; set; }

//        public string Department { get; set; }

//        public string Password { get; set; }
//    }
//}

using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
using EmployeeManagementMVC.Validations;

namespace EmployeeManagementMVC.Models
{
    public class Employee
    {
        [Required]
        public int Id { get; set; }

        [Required]
        [MinLength(15, ErrorMessage = "Name must be at least 15 characters long")]
        [RegularExpression(@"^[A-Za-z\s]+$", ErrorMessage = "Name can contain only alphabets and spaces")]
        public string Name { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [CustomDOBValidation]
        public DateTime DateOfBirth { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [CustomDOJValidation]
        public DateTime DateOfJoining { get; set; }

        [Range(12000, 60000, ErrorMessage = "Salary must be between 12000 and 60000")]
        public decimal? Salary { get; set; }

        [Required]
        [RegularExpression("HR|Accounts|IT", ErrorMessage = "Department must be HR, Accounts or IT")]
        public string Department { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }
    }
}

