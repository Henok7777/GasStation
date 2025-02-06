using Microsoft.AspNetCore.Identity;

namespace GasStation.Models
{
    public class ApplicationRole : IdentityRole<int>
    {
        public string Description { get; set; }
    }
}
