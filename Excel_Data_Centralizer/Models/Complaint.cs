using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Excel_Data_Centralizer.Models
{
    public class Complaint
    {
        [Key, MaxLength(20)]
        public string TicketId { get; set; } = null!;     // TK003902

        [Required, MaxLength(20)]
        public string OrderId { get; set; } = null!;
        [ForeignKey(nameof(OrderId))]
        public Order Order { get; set; } = null!;

        // Full timestamps (keep time of day)
        public DateTime CreatedAt { get; set; }
        public DateTime? ResolvedAt { get; set; }

        // Date keys into the Calendar dimension (role-playing: created / resolved)
        public DateOnly CreatedDate { get; set; }
        [ForeignKey(nameof(CreatedDate))]
        public Calendar CreatedCalendar { get; set; } = null!;

        public DateOnly? ResolvedDate { get; set; }
        [ForeignKey(nameof(ResolvedDate))]
        public Calendar? ResolvedCalendar { get; set; }

        [MaxLength(100)]
        public string? Category { get; set; }             // Rider behaviour, ...

        [Precision(18, 2)]
        public decimal RefundEgp { get; set; }
    }
}
