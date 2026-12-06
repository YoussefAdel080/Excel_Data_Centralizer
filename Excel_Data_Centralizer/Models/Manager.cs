using System.ComponentModel.DataAnnotations;


namespace Excel_Data_Centralizer.Models
{
    /// <summary>Row-level-security style mapping: who can see which scope.</summary>
    public class Manager
    {
        [Key, MaxLength(200)]
        public string ManagerEmail { get; set; } = null!;

        [Required, MaxLength(150)]
        public string ManagerName { get; set; } = null!;

        [Required, MaxLength(20)]
        public string Scope { get; set; } = null!;        // All | City

        [Required, MaxLength(100)]
        public string ScopeValue { get; set; } = null!;   // All | Cairo | ...
    }
}
