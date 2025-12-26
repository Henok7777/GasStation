namespace GasStation.Models
{
    public class Station
    {
        public int StationId { get; set; } 
        public string StationName { get; set; }
        public string Address { get; set; }
        public string Location { get; set; }
        public decimal DieselAmount { get; set; }
        public decimal PetrolAmount { get; set; }
        public DateTime CreatedTime { get; set; } 

        //public virtual ICollection<Manager> Managers { get; set; }
        //public virtual ICollection<Pumper> Pumpers { get; set; }
    }

}
