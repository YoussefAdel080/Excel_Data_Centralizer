using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Excel_Data_Centralizer.Models
{
    public class Calendar
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public DateOnly Date { get; set; }

        public int Year { get; set; }

        [Required, MaxLength(2)]
        public string Quarter { get; set; } = null!;      // Q1..Q4

        public int MonthNo { get; set; }                  // 1..12

        [Required, MaxLength(3)]
        public string Month { get; set; } = null!;        // Jan..Dec

        [Required, MaxLength(7)]
        public string YearMonth { get; set; } = null!;    // 2024-01

        public ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}
