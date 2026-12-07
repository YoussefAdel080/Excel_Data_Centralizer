#nullable enable
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Talabaty.Models;

public class Promo
{
    [Key, MaxLength(50)]
    public string PromoCode { get; set; } = null!;    // WELCOME20

    [Required, MaxLength(200)]
    public string Offer { get; set; } = null!;

    [MaxLength(100)]
    public string? Period { get; set; }               // "Always on" or a date range

    [MaxLength(50)]
    public string? FundedBy { get; set; }             // source column: "Funded by"

    public ICollection<Customer> AcquiredCustomers { get; set; } = new List<Customer>();
    public ICollection<Order> Orders { get; set; } = new List<Order>();
}
