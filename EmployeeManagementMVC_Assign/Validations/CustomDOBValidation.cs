using System.ComponentModel.DataAnnotations;

namespace EmployeeManagementMVC.Validations
{
    public class CustomDOBValidation : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            DateTime dob = (DateTime)value;

            if (dob.Year < 2002 || dob.Year > 2005)
            {
                return new ValidationResult("Date of Birth year must be between 2002 and 2005");
            }

            return ValidationResult.Success;
        }
    }
}
