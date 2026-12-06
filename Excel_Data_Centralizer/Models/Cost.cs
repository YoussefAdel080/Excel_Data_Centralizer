using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;


namespace Excel_Data_Centralizer.Models
{
    public class Cost
    {
        [Key, MaxLength(150)]
        public string Item { get; set; } = null!;

        [Precision(18, 2)]
        public decimal Value { get; set; }

        [MaxLength(20)]
        public string? Unit { get; set; }                 // EGP
    }
}
