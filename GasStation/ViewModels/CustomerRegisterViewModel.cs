using System.ComponentModel.DataAnnotations;

namespace GasStation.ViewModels
{
    public class CustomerRegisterViewModel 
    {
        //We don't need password confirmation when someone is registered by supervisers.
        [Required]
        [DataType(DataType.Password)]
        [Display(Name = "Confirm Password")]
        [Compare("Password", ErrorMessage = "Passwords do not match.")]
        public string ConfirmPassword { get; set; }

    }
}
