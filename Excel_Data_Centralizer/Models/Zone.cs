using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Excel_Data_Centralizer.Models
{
    public class Zone
    {
        [Key, MaxLength(10)]
        public string ZoneId { get; set; } = null!;       // Z01

        [Required, MaxLength(100)]
        public string ZoneName { get; set; } = null!;

        [Required, MaxLength(100)]
        public string CityName { get; set; } = null!;
        [ForeignKey(nameof(CityName))]
        public City City { get; set; } = null!;

        public ICollection<Restaurant> Restaurants { get; set; } = new List<Restaurant>();
        public ICollection<Customer> Customers { get; set; } = new List<Customer>();
        public ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}
