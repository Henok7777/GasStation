using System.ComponentModel.DataAnnotations;

namespace GasStation.ViewModels
{
    public class RegisterViewModel : CustomerRegisterViewModel
    {
        [Required]
        [Display(Name = "Full Name")]
        public string FullName { get; set; }

        [Required]
        [Display(Name = "Username")]
        [MinLength(5), MaxLength(15)]
        public string Username { get; set; }

        [Required]
        [RegularExpression(@"^[0-9]*$", ErrorMessage = "Only numeric digits are allowed.")]
        [MinLength(9), MaxLength(12)]
        public string PhoneNumber { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }

            // We don't need password confirmation when someone is registered by supervisers.
        //[Required]
        //[DataType(DataType.Password)]
        //[Display(Name = "Confirm Password")]
        //[Compare("Password", ErrorMessage = "Passwords do not match.")]
        //public string ConfirmPassword { get; set; }

    }
}
