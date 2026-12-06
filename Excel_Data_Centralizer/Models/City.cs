using System.ComponentModel.DataAnnotations;

namespace Excel_Data_Centralizer.Models
{
    /// <summary>Natural key = city name (Cairo, Giza, Alexandria...).</summary>
    public class City
    {
        [Key, MaxLength(100)]
        public string CityName { get; set; } = null!;

        public ICollection<Zone> Zones { get; set; } = new List<Zone>();
        public ICollection<Rider> Riders { get; set; } = new List<Rider>();
        public ICollection<Customer> Customers { get; set; } = new List<Customer>();
        public ICollection<Target> Targets { get; set; } = new List<Target>();
    }
}
