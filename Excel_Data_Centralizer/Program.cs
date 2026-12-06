using Excel_Data_Centralizer;
using Microsoft.EntityFrameworkCore;

var options = new DbContextOptionsBuilder<WarehouseDbContext>()
    .UseSqlite("Data Source=warehouse.db")
    .Options;

using var context = new WarehouseDbContext(options);