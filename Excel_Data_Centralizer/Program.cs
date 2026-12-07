using Excel_Data_Centralizer;
using Microsoft.EntityFrameworkCore;
using Talabaty.Data;

// Usage:
//   dotnet run                       -> finds the Excel_Data_Files folder next to the project, loads if the db is empty
//   dotnet run -- --reset            -> wipes the db first, then reloads
//   dotnet run -- "C:\other\folder"  -> use a different data folder
var reset = args.Contains("--reset");
var folderArg = args.FirstOrDefault(a => !a.StartsWith("--"));

var options = new DbContextOptionsBuilder<WarehouseDbContext>()
    .UseSqlServer(WarehouseDbContext.ConnectionString)
    .Options;

using var context = new WarehouseDbContext(options);

try
{
    var folder = WarehouseDataLoader.FindDataFolder(folderArg);
    var target = new Microsoft.Data.SqlClient.SqlConnectionStringBuilder(WarehouseDbContext.ConnectionString);
    Console.WriteLine($"Database: {target.InitialCatalog} on {target.DataSource}");

    context.Database.Migrate();   // creates the database (if missing) and applies migrations
    new WarehouseDataLoader(context, folder).LoadAll(reset);
    return 0;
}
catch (Exception ex) when (ex is InvalidDataException or FileNotFoundException or DirectoryNotFoundException)
{
    Console.Error.WriteLine();
    Console.Error.WriteLine(ex.Message);
    return 1;
}
