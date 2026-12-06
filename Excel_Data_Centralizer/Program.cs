using Excel_Data_Centralizer;
using Microsoft.EntityFrameworkCore;

var options = new DbContextOptionsBuilder<WarehouseDbContext>()
    .UseSqlite(WarehouseDbContext.ConnectionString)
    .Options;

using var context = new WarehouseDbContext(options);

context.Database.Migrate();   // creates the db and applies migrations

// ... load Excel data here, then:
// context.SaveChanges();