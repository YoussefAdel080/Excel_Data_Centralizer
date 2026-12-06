using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Excel_Data_Centralizer.Models
{
    public class Restaurant
    {
        [Key, MaxLength(10)]
        public string RestaurantId { get; set; } = null!; // R001

        [Required, MaxLength(150)]
        public string RestaurantName { get; set; } = null!;

        [Required, MaxLength(10)]
        public string ZoneId { get; set; } = null!;
        [ForeignKey(nameof(ZoneId))]
        public Zone Zone { get; set; } = null!;

        [MaxLength(50)]
        public string? Type { get; set; }                 // Cloud Kitchen, ...

        [MaxLength(50)]
        public string? Cuisine { get; set; }

        [Precision(5, 4)]
        public decimal CommissionPct { get; set; }        // 0.22 = 22%

        public DateOnly JoinDate { get; set; }
        [ForeignKey(nameof(JoinDate))]
        public Calendar JoinCalendar { get; set; } = null!;

        public ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}
