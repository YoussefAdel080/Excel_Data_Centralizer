using Excel_Data_Centralizer;
using Microsoft.EntityFrameworkCore;
using Excel_Data_Centralizer.Data;

// Usage:
//   dotnet run                       -> finds the Excel_Data_Files folder next to the project, loads if the db is empty
//   dotnet run -- --reset            -> wipes the db first, then reloads
//   dotnet run -- "C:\other\folder"  -> use a different data folder
var reset = args.Contains("--reset");
var folderArg = args.FirstOrDefault(a => !a.StartsWith("--"));

var options = new DbContextOptionsBuilder<WarehouseDbContext>()
    .UseSqlite(WarehouseDbContext.ConnectionString)
    .Options;

using var context = new WarehouseDbContext(options);

try
{
    var folder = WarehouseDataLoader.FindDataFolder(folderArg);
    Console.WriteLine($"Database file: {WarehouseDbContext.DatabasePath}");

    context.Database.Migrate();   // creates the database and applies migrations
    new WarehouseDataLoader(context, folder).LoadAll(reset);
    return 0;
}
catch (Exception ex) when (ex is InvalidDataException or FileNotFoundException or DirectoryNotFoundException)
{
    Console.Error.WriteLine();
    Console.Error.WriteLine(ex.Message);
    return 1;
}