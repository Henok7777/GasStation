using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace GasStation.Models
{
    public class Manager : IdentityUser<int>
    {
        [Required]
        [MaxLength(40), MinLength(5)]
        public string FullName { get; set; }

        public DateTime CreatedTime { get; set; }
        public bool ForcePasswordChange { get; set; } = true; // Default to true

        public int? RegisteredById { get; set; } // FK to the user who registered this account
        public virtual ApplicationUser RegisteredBy { get; set; } // Navigation property

        public int StationId { get; set; } // Foreign key to Stations
        //public int AssignedBy { get; set; } // Foreign key to Users (SuperAdmin)
        public DateTime AssignedDate { get; set; } // Assignment timestamp

        // Navigation properties
        public virtual Station Station { get; set; }
        //public virtual ApplicationUser AssignedByUser { get; set; }
    }
}