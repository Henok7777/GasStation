using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace GasStation.Models
{
    public class Customer : IdentityUser<int>
    {
        [Required]
        [MaxLength(40), MinLength(5)]
        public string FullName { get; set; }

        public DateTime CreatedTime { get; set; }

        public virtual ApplicationUser RegisteredBy { get; set; } // Navigation property
    }
}
