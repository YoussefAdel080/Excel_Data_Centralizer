#nullable enable
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Talabaty.Models;

/// <summary>Cost assumptions, e.g. "Rider cost per delivered order" = 30 EGP.</summary>
public class CostAssumption
{
    [Key, MaxLength(150)]
    public string Item { get; set; } = null!;

    [Precision(18, 2)]
    public decimal Value { get; set; }

    [MaxLength(20)]
    public string? Unit { get; set; }                 // EGP
}
