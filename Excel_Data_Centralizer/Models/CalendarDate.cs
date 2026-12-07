#nullable enable
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Talabaty.Models;

/// <summary>
/// Date dimension (Power BI "Calendar" table). One row per day; Date is the primary key.
/// Referenced by Order.OrderDate, Complaint.CreatedDate/ResolvedDate,
/// Customer.SignupDate, Restaurant.JoinDate and Rider.JoinDate.
/// Only Order has a back-collection; the others are one-way navigations
/// because several of them point at the same table.
/// </summary>
public class CalendarDate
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
