using System.ComponentModel.DataAnnotations;

namespace UserApi_MySql_ADONet.Models
{
    public class User
    {
        [Required]
        public int Id { get; set; }

        [Required]
        [MinLength(15, ErrorMessage = "Name must be at least 15 characters")]
        [RegularExpression(@"^[A-Za-z\s]+$", ErrorMessage = "Only alphabets and spaces allowed")]
        public string Name { get; set; }

        [Required]
        public DateTime DateOfBirth { get; set; }

        [Required]
        public DateTime DateOfJoining { get; set; }

        [Range(12000, 60000)]
        public decimal? Salary { get; set; }

        [Required]
        [RegularExpression("HR|Accts|IT")]
        public string Dept { get; set; }

        [Required]
        public string Password { get; set; }
    }
}
