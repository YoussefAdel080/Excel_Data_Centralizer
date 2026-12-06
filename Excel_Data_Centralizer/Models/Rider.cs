using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Excel_Data_Centralizer.Models
{
    public class Rider
    {
        [Key, MaxLength(10)]
        public string RiderId { get; set; } = null!;      // RD001

        [Required, MaxLength(100)]
        public string CityName { get; set; } = null!;
        [ForeignKey(nameof(CityName))]
        public City City { get; set; } = null!;

        public DateOnly JoinDate { get; set; }
        [ForeignKey(nameof(JoinDate))]
        public Calendar JoinCalendar { get; set; } = null!;

        public ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}
