using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace GasStation.Models
{
    public class ApplicationUser : IdentityUser<int>
    {
        [Required]
        [MaxLength(40), MinLength(5)]
        public string FullName { get; set; }

        public DateTime CreatedTime { get; set; }
        public bool ForcePasswordChange { get; set; } = true; // Default to true

        public int? RegisteredById { get; set; } // FK to the user who registered this account
        public int? StationId { get; set; } // The users station if they are employee
        public virtual ApplicationUser RegisteredBy { get; set; } // Navigation property

    }
}
