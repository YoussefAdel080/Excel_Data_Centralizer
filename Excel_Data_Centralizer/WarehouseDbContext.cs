#nullable enable
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Talabaty.Models;

namespace Talabaty.Data;

public class WarehouseDbContext : DbContext
{
    /// <summary>
    /// SQL Server connection string. Set the WAREHOUSE_CONN environment variable to point at
    /// your server (local SQL Server, Azure SQL, ...). Without it, SQL Server LocalDB is used
    /// (installed with Visual Studio).
    /// </summary>
    public static string ConnectionString =>
        Environment.GetEnvironmentVariable("WAREHOUSE_CONN")
        ?? @"Server=(localdb)\MSSQLLocalDB;Database=TalabatyWarehouse;Trusted_Connection=True;TrustServerCertificate=True";

    public WarehouseDbContext(DbContextOptions<WarehouseDbContext> options)
        : base(options)
    {
    }

    // Dimensions
    public DbSet<CalendarDate> Calendar { get; set; } = null!;
    public DbSet<City> Cities { get; set; } = null!;
    public DbSet<Zone> Zones { get; set; } = null!;
    public DbSet<Restaurant> Restaurants { get; set; } = null!;
    public DbSet<Rider> Riders { get; set; } = null!;
    public DbSet<Promo> Promos { get; set; } = null!;
    public DbSet<Customer> Customers { get; set; } = null!;

    // Facts
    public DbSet<Order> Orders { get; set; } = null!;
    public DbSet<Complaint> Complaints { get; set; } = null!;

    // Reference / planning
    public DbSet<CostAssumption> CostAssumptions { get; set; } = null!;
    public DbSet<Target> Targets { get; set; } = null!;
    public DbSet<Manager> Managers { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Table names
        modelBuilder.Entity<CalendarDate>().ToTable("DimCalendar");
        modelBuilder.Entity<City>().ToTable("DimCity");
        modelBuilder.Entity<Zone>().ToTable("DimZone");
        modelBuilder.Entity<Restaurant>().ToTable("DimRestaurant");
        modelBuilder.Entity<Rider>().ToTable("DimRider");
        modelBuilder.Entity<Promo>().ToTable("DimPromo");
        modelBuilder.Entity<Customer>().ToTable("DimCustomer");
        modelBuilder.Entity<Order>().ToTable("FactOrders");
        modelBuilder.Entity<Complaint>().ToTable("FactComplaints");
        modelBuilder.Entity<CostAssumption>().ToTable("RefCostAssumptions");
        modelBuilder.Entity<Target>().ToTable("RefTargets");
        modelBuilder.Entity<Manager>().ToTable("RefManagers");

        // Warehouse data is loaded, not edited: never cascade deletes
        foreach (var fk in modelBuilder.Model.GetEntityTypes()
                     .SelectMany(e => e.GetForeignKeys()))
        {
            fk.DeleteBehavior = DeleteBehavior.Restrict;
        }

        // Calendar: Date is the key and is supplied by you, never generated
        modelBuilder.Entity<CalendarDate>(e =>
        {
            e.HasKey(c => c.Date);
            e.Property(c => c.Date).ValueGeneratedNever();
            e.HasIndex(c => new { c.Year, c.MonthNo });
            e.HasIndex(c => c.YearMonth);
        });

        // Order: calendar link is the only one with a back-collection
        modelBuilder.Entity<Order>(e =>
        {
            e.HasOne(o => o.Calendar)
             .WithMany(c => c.Orders)
             .HasForeignKey(o => o.OrderDate);

            e.HasIndex(o => o.OrderDateTime);
            e.HasIndex(o => o.Status);
        });

        // Complaint: two roles into the same calendar table (created / resolved)
        modelBuilder.Entity<Complaint>(e =>
        {
            e.HasOne(c => c.CreatedCalendar)
             .WithMany()
             .HasForeignKey(c => c.CreatedDate);

            e.HasOne(c => c.ResolvedCalendar)
             .WithMany()
             .HasForeignKey(c => c.ResolvedDate);

            e.HasIndex(c => c.Category);
        });

        modelBuilder.Entity<Customer>()
            .HasOne(c => c.SignupCalendar).WithMany().HasForeignKey(c => c.SignupDate);

        modelBuilder.Entity<Restaurant>()
            .HasOne(r => r.JoinCalendar).WithMany().HasForeignKey(r => r.JoinDate);

        modelBuilder.Entity<Rider>()
            .HasOne(r => r.JoinCalendar).WithMany().HasForeignKey(r => r.JoinDate);

        // Customer -> Promo (acquisition promo) and Order -> Promo are separate relationships
        modelBuilder.Entity<Customer>()
            .HasOne(c => c.AcquisitionPromo)
            .WithMany(p => p.AcquiredCustomers)
            .HasForeignKey(c => c.AcquisitionPromoCode);

        modelBuilder.Entity<Order>()
            .HasOne(o => o.Promo)
            .WithMany(p => p.Orders)
            .HasForeignKey(o => o.PromoCode);

        // Target key (Year + CityName) is declared by [PrimaryKey] on the class
    }
}

/// <summary>
/// Lets "dotnet ef migrations add / database update" create the context
/// without needing a running app or Program.cs.
/// </summary>
public class WarehouseDbContextFactory : IDesignTimeDbContextFactory<WarehouseDbContext>
{
    public WarehouseDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<WarehouseDbContext>()
            .UseSqlServer(WarehouseDbContext.ConnectionString)
            .Options;

        return new WarehouseDbContext(options);
    }
}
