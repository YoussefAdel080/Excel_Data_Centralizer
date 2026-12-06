using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Excel_Data_Centralizer.Models
{
    /// <summary>Monthly revenue target per city per year (kept wide, as in the source file).</summary>
    [PrimaryKey(nameof(Year), nameof(CityName))]
    public class Target
    {
        public int Year { get; set; }

        [MaxLength(100)]
        public string CityName { get; set; } = null!;
        [ForeignKey(nameof(CityName))]
        public City City { get; set; } = null!;

        [Precision(18, 2)] public decimal Jan { get; set; }
        [Precision(18, 2)] public decimal Feb { get; set; }
        [Precision(18, 2)] public decimal Mar { get; set; }
        [Precision(18, 2)] public decimal Apr { get; set; }
        [Precision(18, 2)] public decimal May { get; set; }
        [Precision(18, 2)] public decimal Jun { get; set; }
        [Precision(18, 2)] public decimal Jul { get; set; }
        [Precision(18, 2)] public decimal Aug { get; set; }
        [Precision(18, 2)] public decimal Sep { get; set; }
        [Precision(18, 2)] public decimal Oct { get; set; }
        [Precision(18, 2)] public decimal Nov { get; set; }
        [Precision(18, 2)] public decimal Dec { get; set; }
    }
}
