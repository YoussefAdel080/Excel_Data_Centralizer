#nullable enable
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Talabaty.Models;

public class Order
{
    [Key, MaxLength(20)]
    public string OrderId { get; set; } = null!;      // TL0075339

    public DateTime OrderDateTime { get; set; }

    /// <summary>Date part of OrderDateTime, FK to the Calendar dimension.</summary>
    public DateOnly OrderDate { get; set; }
    [ForeignKey(nameof(OrderDate))]
    public CalendarDate Calendar { get; set; } = null!;

    [Required, MaxLength(20)]
    public string CustomerId { get; set; } = null!;
    [ForeignKey(nameof(CustomerId))]
    public Customer Customer { get; set; } = null!;

    [Required, MaxLength(10)]
    public string RestaurantId { get; set; } = null!;
    [ForeignKey(nameof(RestaurantId))]
    public Restaurant Restaurant { get; set; } = null!;

    [Required, MaxLength(10)]
    public string ZoneId { get; set; } = null!;
    [ForeignKey(nameof(ZoneId))]
    public Zone Zone { get; set; } = null!;

    [MaxLength(10)]
    public string? RiderId { get; set; }              // null for cancelled orders
    [ForeignKey(nameof(RiderId))]
    public Rider? Rider { get; set; }

    [MaxLength(50)]
    public string? PromoCode { get; set; }
    [ForeignKey(nameof(PromoCode))]
    public Promo? Promo { get; set; }

    [Precision(18, 2)] public decimal Subtotal { get; set; }
    [Precision(18, 2)] public decimal Fee { get; set; }
    [Precision(18, 2)] public decimal PromoDiscount { get; set; }

    public double? DeliveryMinutes { get; set; }      // null when not delivered

    [Required, MaxLength(30)]
    public string Status { get; set; } = null!;       // Delivered, Cancelled, ...

    /// <summary>"Peak" or "Off Peak".</summary>
    [Required, MaxLength(10)]
    public string Peak { get; set; } = null!;

    [MaxLength(200)]
    public string? CancelReason { get; set; }

    public ICollection<Complaint> Complaints { get; set; } = new List<Complaint>();
}
