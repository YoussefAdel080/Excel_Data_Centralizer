using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Excel_Data_Centralizer.Models
{
    public class Customer
    {
        [Key, MaxLength(20)]
        public string CustomerId { get; set; } = null!;   // C000030

        public DateOnly SignupDate { get; set; }
        [ForeignKey(nameof(SignupDate))]
        public CalendarDate SignupCalendar { get; set; } = null!;

        [Required, MaxLength(100)]
        public string CityName { get; set; } = null!;
        [ForeignKey(nameof(CityName))]
        public City City { get; set; } = null!;

        [Required, MaxLength(10)]
        public string ZoneId { get; set; } = null!;
        [ForeignKey(nameof(ZoneId))]
        public Zone Zone { get; set; } = null!;

        [MaxLength(50)]
        public string? AcquisitionPromoCode { get; set; }
        [ForeignKey(nameof(AcquisitionPromoCode))]
        public Promo? AcquisitionPromo { get; set; }

        public ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}
