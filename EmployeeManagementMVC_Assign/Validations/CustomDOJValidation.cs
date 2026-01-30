using System.ComponentModel.DataAnnotations;

namespace EmployeeManagementMVC.Validations
{
    public class CustomDOJValidation : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            DateTime doj = (DateTime)value;

            if (doj > DateTime.Today)
            {
                return new ValidationResult("Date of Joining cannot be greater than today");
            }

            return ValidationResult.Success;
        }
    }
}
