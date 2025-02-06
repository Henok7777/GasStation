using GasStation.Models;

namespace GasStation.Models
{
    public class Order
    {
        public int OrderID { get; set; } 
        public int CustomerId { get; set; } // Foreign key for Users table
        public int StationID { get; set; } // Foreign key for Stations table
        public DateTime OrderTimeStamp { get; set; } // Timestamp of the order
        public int ProductID { get; set; } // Foreign key for Products table


        // Navigation properties
        public virtual ApplicationUser Customer { get; set; } // Reference to the customer
        public virtual Station Station { get; set; } // Reference to the station
        public virtual Product Product { get; set; } // Reference to the product
    }
}
