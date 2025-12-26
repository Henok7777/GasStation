namespace GasStation.Models
{
    public class Product
    {
        public int ProductId { get; set; } 
        public string GasType { get; set; } // Gas type, e.g., Petrol, Diesel
        public decimal Price { get; set; } // Price per Liter
        public DateTime LastUpdatedTime { get; set; } // Record creation time
    }
}
