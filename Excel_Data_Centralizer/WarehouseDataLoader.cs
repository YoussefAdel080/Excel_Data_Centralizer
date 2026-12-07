#nullable enable
using System.Globalization;
using System.Text;
using Microsoft.EntityFrameworkCore;
// If you changed the namespaces of the models / context to Excel_Data_Centralizer,
// delete these two lines.
using Talabaty.Data;
using Talabaty.Models;

namespace Excel_Data_Centralizer;

/// <summary>
/// Loads the "*_clean.csv" files from the Excel_Data_Files folder into the warehouse,
/// in foreign-key order, inside ONE transaction (all or nothing).
/// </summary>
public sealed class WarehouseDataLoader
{
    private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    // Exact files used from Excel_Data_Files (the cleaned set, 2023-2025).
    private const string ZonesFile = "master_zones_clean.csv";
    private const string PromosFile = "master_promos_clean.csv";
    private const string RestaurantsFile = "master_restaurants_clean.csv";
    private const string RidersFile = "master_riders_clean.csv";
    private const string CustomersFile = "master_customers_clean.csv";
    private const string OrdersFile = "orders_clean.csv";            // all months in one file
    private const string ComplaintsFile = "complaints_clean.csv";
    private const string CostsFile = "master_costs_clean.csv";
    private const string TargetsFile = "gmv_targets_clean.csv";
    private const string ManagersFile = "managers_clean.csv";

    // Text the cleaned files use instead of an empty cell.
    private static readonly HashSet<string> NoValueMarkers =
        new(StringComparer.OrdinalIgnoreCase) { "No Promo", "Not Applicable", "N/A", "None" };

    private readonly WarehouseDbContext _db;
    private readonly string _folder;
    private readonly List<string> _problems = new();

    public WarehouseDataLoader(WarehouseDbContext db, string folder)
    {
        _db = db;
        _folder = folder;
    }

    /// <summary>
    /// Finds the data folder. Uses the given path if there is one; otherwise looks for a folder
    /// called Excel_Data_Files in the project folder and every folder above it
    /// (so it works when the data sits next to the project, and from bin/Debug).
    /// </summary>
    public static string FindDataFolder(string? explicitPath)
    {
        if (!string.IsNullOrWhiteSpace(explicitPath))
        {
            var given = Path.GetFullPath(explicitPath);
            return Resolve(given)
                ?? throw new DirectoryNotFoundException($"'{given}' does not contain {OrdersFile}.");
        }

        foreach (var start in new[] { AppContext.BaseDirectory, Directory.GetCurrentDirectory() })
        {
            for (var dir = new DirectoryInfo(start); dir != null; dir = dir.Parent)
            {
                var found = Resolve(Path.Combine(dir.FullName, "Excel_Data_Files"));
                if (found != null) return found;
            }
        }

        throw new DirectoryNotFoundException(
            "Could not find a folder called 'Excel_Data_Files' next to the project (or above it). " +
            "Pass the folder path as the first argument.");
    }

    private static string? Resolve(string candidate)
    {
        if (File.Exists(Path.Combine(candidate, OrdersFile))) return candidate;

        // in case the archive was extracted into a folder of the same name
        var nested = Path.Combine(candidate, "Excel_Data_Files");
        return File.Exists(Path.Combine(nested, OrdersFile)) ? nested : null;
    }

    public void LoadAll(bool reset)
    {
        if (!reset && (_db.Cities.Any() || _db.Calendar.Any() || _db.Orders.Any()))
        {
            Console.WriteLine("The database already contains data. Run again with --reset to wipe it and reload.");
            return;
        }

        Console.WriteLine($"Reading CSV files from: {_folder}");

        // ---------- 1. READ ----------
        var zones = Rows(ZonesFile).Select(r => new Zone
        {
            ZoneId = r.Text("ZoneID"),
            ZoneName = r.Text("ZoneName"),
            CityName = NormalizeCity(r.Text("City")),
        }).ToList();

        var promos = Rows(PromosFile).Select(r => new Promo
        {
            PromoCode = r.Text("PromoCode"),
            Offer = r.Text("Offer"),
            Period = r.TextOpt("Period"),
            FundedBy = r.TextOpt("FundedBy", "Funded by"),
        }).ToList();

        var restaurants = Rows(RestaurantsFile).Select(r => new Restaurant
        {
            RestaurantId = r.Text("RestaurantID"),
            RestaurantName = r.Text("RestaurantName"),
            ZoneId = r.Text("ZoneID"),
            Type = r.TextOpt("Type"),
            Cuisine = r.TextOpt("Cuisine"),
            CommissionPct = r.DecimalReq("CommissionPct"),
            JoinDate = r.DateReq("JoinDate"),
        }).ToList();

        var riders = Rows(RidersFile).Select(r => new Rider
        {
            RiderId = r.Text("RiderID"),
            CityName = NormalizeCity(r.Text("City")),
            JoinDate = r.DateReq("JoinDate"),
        }).ToList();

        var customers = Rows(CustomersFile).Select(r => new Customer
        {
            CustomerId = r.Text("CustomerID"),
            SignupDate = r.DateReq("SignupDate"),
            CityName = NormalizeCity(r.Text("City")),
            ZoneId = r.Text("ZoneID"),
            AcquisitionPromoCode = NoneToNull(r.TextOpt("AcquisitionPromo", "AcquisitionPromoCode")),
            Reordered60D = r.BoolReq("Reordered60d"),   // 0 / 1
        }).ToList();

        var orders = Rows(OrdersFile).Select(r =>
        {
            var placedAt = r.DateTimeReq("OrderDateTime");
            return new Order
            {
                OrderId = r.Text("OrderID"),
                OrderDateTime = placedAt,
                OrderDate = DateOnly.FromDateTime(placedAt),
                CustomerId = r.Text("CustomerID"),
                RestaurantId = r.Text("RestaurantID"),
                ZoneId = r.Text("ZoneID"),
                RiderId = r.TextOpt("RiderID"),                       // empty for cancelled orders
                PromoCode = NoneToNull(r.TextOpt("PromoCode")),       // "No Promo" -> null
                Subtotal = r.DecimalReq("Subtotal"),
                Fee = r.DecimalReq("DeliveryFee", "Fee"),
                PromoDiscount = r.DecimalOpt("Discount", "PromoDiscount") ?? 0m,
                DeliveryMinutes = r.DoubleOpt("DeliveryMinutes"),     // empty for cancelled orders
                Status = r.Text("Status"),
                Peak = NormalizePeak(r.Text("Peak")),                 // "Peak" / "Off Peak"
                CancelReason = NoneToNull(r.TextOpt("CancelReason")), // "Not Applicable" -> null
            };
        }).ToList();

        var complaints = Rows(ComplaintsFile).Select(r =>
        {
            var created = r.DateTimeReq("CreatedAt");
            var resolved = r.DateTimeOpt("ResolvedAt");
            return new Complaint
            {
                TicketId = r.Text("TicketID"),
                OrderId = r.Text("OrderID"),
                CreatedAt = created,
                CreatedDate = DateOnly.FromDateTime(created),
                ResolvedAt = resolved,
                ResolvedDate = resolved.HasValue ? DateOnly.FromDateTime(resolved.Value) : null,
                Category = r.TextOpt("Category"),
                RefundEgp = r.DecimalOpt("RefundEGP", "RefundEgp") ?? 0m,
            };
        }).ToList();

        var costs = Rows(CostsFile).Select(r => new CostAssumption
        {
            Item = r.Text("Item"),
            Value = r.DecimalReq("Value"),
            Unit = r.TextOpt("Unit"),
        }).ToList();

        var targets = Rows(TargetsFile).Select(r =>
        {
            decimal M(string month) => r.DecimalOpt(month) ?? 0m;
            return new Target
            {
                Year = r.IntReq("Year"),
                CityName = NormalizeCity(r.Text("City")),
                Jan = M("Jan"), Feb = M("Feb"), Mar = M("Mar"), Apr = M("Apr"),
                May = M("May"), Jun = M("Jun"), Jul = M("Jul"), Aug = M("Aug"),
                Sep = M("Sep"), Oct = M("Oct"), Nov = M("Nov"), Dec = M("Dec"),
            };
        }).ToList();

        var managers = Rows(ManagersFile).Select(r => new Manager
        {
            ManagerEmail = r.Text("ManagerEmail"),
            ManagerName = r.Text("ManagerName"),
            Scope = r.Text("Scope"),
            ScopeValue = r.Text("ScopeValue"),
        }).ToList();

        // ---------- 2. DERIVED DIMENSIONS ----------
        var cities = BuildCities(zones, riders, customers, targets);
        var calendar = BuildCalendar(orders, complaints, customers, restaurants, riders);

        // ---------- 3. VALIDATE ----------
        Unique("DimZone", zones, z => z.ZoneId);
        Unique("DimPromo", promos, p => p.PromoCode);
        Unique("DimRestaurant", restaurants, x => x.RestaurantId);
        Unique("DimRider", riders, x => x.RiderId);
        Unique("DimCustomer", customers, x => x.CustomerId);
        Unique("FactOrders", orders, x => x.OrderId);
        Unique("FactComplaints", complaints, x => x.TicketId);
        Unique("RefCostAssumptions", costs, x => x.Item);
        Unique("RefTargets", targets, x => (x.Year, x.CityName));
        Unique("RefManagers", managers, x => x.ManagerEmail);

        var zoneIds = zones.Select(z => z.ZoneId).ToHashSet();
        var promoCodes = promos.Select(p => p.PromoCode).ToHashSet();
        var restaurantIds = restaurants.Select(x => x.RestaurantId).ToHashSet();
        var riderIds = riders.Select(x => x.RiderId).ToHashSet();
        var customerIds = customers.Select(x => x.CustomerId).ToHashSet();
        var orderIds = orders.Select(x => x.OrderId).ToHashSet();

        CheckFk("DimRestaurant", "ZoneID", restaurants, x => x.ZoneId, zoneIds);
        CheckFk("DimCustomer", "ZoneID", customers, x => x.ZoneId, zoneIds);
        CheckFk("DimCustomer", "AcquisitionPromo", customers, x => x.AcquisitionPromoCode, promoCodes);
        CheckFk("FactOrders", "ZoneID", orders, x => x.ZoneId, zoneIds);
        CheckFk("FactOrders", "CustomerID", orders, x => x.CustomerId, customerIds);
        CheckFk("FactOrders", "RestaurantID", orders, x => x.RestaurantId, restaurantIds);
        CheckFk("FactOrders", "RiderID", orders, x => x.RiderId, riderIds);
        CheckFk("FactOrders", "PromoCode", orders, x => x.PromoCode, promoCodes);
        CheckFk("FactComplaints", "OrderID", complaints, x => x.OrderId, orderIds);

        var badPeak = orders.Select(o => o.Peak)
            .Where(p => p is not ("Peak" or "Off Peak"))
            .Distinct().Take(5).ToList();
        if (badPeak.Count > 0)
        {
            _problems.Add($"FactOrders.Peak: expected 'Peak' or 'Off Peak', found e.g. {string.Join(", ", badPeak.Select(p => $"'{p}'"))}");
        }

        if (_problems.Count > 0)
        {
            throw new InvalidDataException(
                "Nothing was loaded because of these data problems:\n - " + string.Join("\n - ", _problems));
        }

        // Not blocking, but worth knowing about
        var backwards = complaints.Count(c => c.ResolvedAt.HasValue && c.ResolvedAt < c.CreatedAt);
        if (backwards > 0)
        {
            Console.WriteLine($"  warning: {backwards:N0} complaints have ResolvedAt earlier than CreatedAt (loaded as-is).");
        }

        // ---------- 4. WRITE (one transaction, FK order) ----------
        _db.ChangeTracker.AutoDetectChangesEnabled = false;
        using var tx = _db.Database.BeginTransaction();

        if (reset)
        {
            Console.WriteLine("Wiping existing data...");
            Wipe();
        }

        Save("DimCity", cities);
        Save("DimCalendar", calendar);
        Save("DimZone", zones);
        Save("DimPromo", promos);
        Save("DimRestaurant", restaurants);
        Save("DimRider", riders);
        Save("DimCustomer", customers);
        Save("FactOrders", orders);
        Save("FactComplaints", complaints);
        Save("RefCostAssumptions", costs);
        Save("RefTargets", targets);
        Save("RefManagers", managers);

        tx.Commit();
        Console.WriteLine("Done. All data loaded.");
    }

    // ====================== derived dimensions ======================

    private static List<City> BuildCities(
        List<Zone> zones, List<Rider> riders, List<Customer> customers, List<Target> targets)
    {
        return zones.Select(z => z.CityName)
            .Concat(riders.Select(x => x.CityName))
            .Concat(customers.Select(x => x.CityName))
            .Concat(targets.Select(x => x.CityName))
            .Distinct()
            .OrderBy(c => c, StringComparer.Ordinal)
            .Select(c => new City { CityName = c })
            .ToList();
    }

    /// <summary>One row per day from the earliest to the latest date used anywhere.</summary>
    private static List<CalendarDate> BuildCalendar(
        List<Order> orders, List<Complaint> complaints, List<Customer> customers,
        List<Restaurant> restaurants, List<Rider> riders)
    {
        var dates = new List<DateOnly>();
        dates.AddRange(orders.Select(o => o.OrderDate));
        dates.AddRange(complaints.Select(c => c.CreatedDate));
        dates.AddRange(complaints.Where(c => c.ResolvedDate.HasValue).Select(c => c.ResolvedDate!.Value));
        dates.AddRange(customers.Select(c => c.SignupDate));
        dates.AddRange(restaurants.Select(r => r.JoinDate));
        dates.AddRange(riders.Select(r => r.JoinDate));

        if (dates.Count == 0) throw new InvalidDataException("No dates were found in any file.");

        var min = dates.Min();
        var max = dates.Max();
        Console.WriteLine($"  calendar range: {min:yyyy-MM-dd} to {max:yyyy-MM-dd}");

        var result = new List<CalendarDate>();
        for (var d = min; d <= max; d = d.AddDays(1))
        {
            result.Add(new CalendarDate
            {
                Date = d,
                Year = d.Year,
                Quarter = $"Q{(d.Month - 1) / 3 + 1}",
                MonthNo = d.Month,
                Month = Inv.DateTimeFormat.GetAbbreviatedMonthName(d.Month),
                YearMonth = d.ToString("yyyy-MM", Inv),
            });
        }

        return result;
    }

    private static string NormalizeCity(string city) =>
        Inv.TextInfo.ToTitleCase(city.Trim().ToLowerInvariant());

    /// <summary>Accepts "peak", "OFF PEAK", "off-peak"... and returns "Peak" or "Off Peak"; anything else is kept and reported.</summary>
    private static string NormalizePeak(string value)
    {
        var key = new string(value.Where(char.IsLetter).Select(char.ToLowerInvariant).ToArray());
        return key switch
        {
            "peak" => "Peak",
            "offpeak" => "Off Peak",
            _ => value,
        };
    }

    private static string? NoneToNull(string? value) =>
        value is null || NoValueMarkers.Contains(value) ? null : value;

    // ====================== validation helpers ======================

    private void Unique<T, TKey>(string table, IEnumerable<T> items, Func<T, TKey> key) where TKey : notnull
    {
        var duplicates = items.GroupBy(key)
            .Where(g => g.Count() > 1)
            .Select(g => g.Key)
            .Take(5)
            .ToList();

        if (duplicates.Count > 0)
        {
            _problems.Add($"{table}: duplicate primary key values, e.g. {string.Join(", ", duplicates)}");
        }
    }

    private void CheckFk<T>(
        string table, string column, IEnumerable<T> rows, Func<T, string?> key, HashSet<string> valid)
    {
        var missing = rows.Select(key)
            .Where(k => k != null && !valid.Contains(k))
            .Distinct()
            .Take(6)
            .ToList();

        if (missing.Count > 0)
        {
            _problems.Add($"{table}.{column}: values that do not exist in the parent table, e.g. {string.Join(", ", missing)}");
        }
    }

    // ====================== writing ======================

    private void Save<T>(string table, IReadOnlyList<T> items) where T : class
    {
        foreach (var batch in items.Chunk(5000))
        {
            _db.Set<T>().AddRange(batch);
            _db.SaveChanges();
            _db.ChangeTracker.Clear();
        }

        Console.WriteLine($"  {table}: {items.Count:N0} rows");
    }

    private void Wipe()
    {
        // children first
        _db.Complaints.ExecuteDelete();
        _db.Orders.ExecuteDelete();
        _db.Customers.ExecuteDelete();
        _db.Riders.ExecuteDelete();
        _db.Restaurants.ExecuteDelete();
        _db.Targets.ExecuteDelete();
        _db.Zones.ExecuteDelete();
        _db.Promos.ExecuteDelete();
        _db.Cities.ExecuteDelete();
        _db.Calendar.ExecuteDelete();
        _db.CostAssumptions.ExecuteDelete();
        _db.Managers.ExecuteDelete();
    }

    // ====================== reading CSV ======================

    private IEnumerable<CsvRow> Rows(string fileName)
    {
        var path = Path.Combine(_folder, fileName);
        if (!File.Exists(path)) throw new FileNotFoundException($"Could not find '{fileName}' in '{_folder}'.");
        return ReadCsv(path);   // streamed: rows are read one at a time
    }

    private static IEnumerable<CsvRow> ReadCsv(string path)
    {
        var fileName = Path.GetFileName(path);

        // FileShare.ReadWrite lets us read a file that is open in Excel; the BOM is detected and skipped
        using var reader = new StreamReader(
            new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite),
            Encoding.UTF8, detectEncodingFromByteOrderMarks: true);

        Dictionary<string, int>? columns = null;
        var number = 0;

        foreach (var record in ParseCsv(reader))
        {
            number++;

            if (columns is null)
            {
                columns = new Dictionary<string, int>();
                for (var i = 0; i < record.Count; i++)
                {
                    var name = CsvRow.Normalize(record[i]);
                    if (name.Length > 0 && !columns.ContainsKey(name)) columns[name] = i;
                }

                continue;
            }

            var cells = record.Select(c => c.Trim()).Select(c => c.Length == 0 ? null : c).ToArray();
            if (cells.All(c => c is null)) continue;   // blank line

            yield return new CsvRow(fileName, number, columns, cells);
        }

        if (columns is null) throw new InvalidDataException($"{fileName} is empty.");
    }

    /// <summary>Minimal CSV parser: commas, "quoted, fields", "" escapes, \r\n or \n line ends.</summary>
    private static IEnumerable<List<string>> ParseCsv(TextReader reader)
    {
        var field = new StringBuilder();
        var record = new List<string>();
        var inQuotes = false;
        var started = false;   // anything seen on this line

        int next;
        while ((next = reader.Read()) != -1)
        {
            var ch = (char)next;

            if (inQuotes)
            {
                if (ch == '"')
                {
                    if (reader.Peek() == '"') { reader.Read(); field.Append('"'); }
                    else inQuotes = false;
                }
                else field.Append(ch);
                continue;
            }

            switch (ch)
            {
                case '"':
                    inQuotes = true;
                    started = true;
                    break;
                case ',':
                    record.Add(field.ToString());
                    field.Clear();
                    started = true;
                    break;
                case '\r':
                    break;
                case '\n':
                    if (started)
                    {
                        record.Add(field.ToString());
                        yield return record;
                    }

                    record = new List<string>();
                    field.Clear();
                    started = false;
                    break;
                default:
                    field.Append(ch);
                    started = true;
                    break;
            }
        }

        if (started)
        {
            record.Add(field.ToString());
            yield return record;
        }
    }
}

/// <summary>One data row, with forgiving column lookup and clear error messages.</summary>
internal sealed class CsvRow
{
    private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    private static readonly string[] DateTimeFormats =
    {
        "yyyy-MM-dd HH:mm:ss", "yyyy-MM-dd HH:mm", "yyyy-MM-dd", "yyyy-MM-ddTHH:mm:ss",
        "dd.MM.yyyy HH:mm:ss", "dd.MM.yyyy HH:mm", "dd.MM.yyyy",
        "dd/MM/yyyy HH:mm:ss", "dd/MM/yyyy HH:mm", "dd/MM/yyyy",
    };

    private readonly Dictionary<string, int> _columns;
    private readonly string?[] _cells;

    public string Source { get; }
    public int Number { get; }

    public CsvRow(string source, int number, Dictionary<string, int> columns, string?[] cells)
    {
        Source = source;
        Number = number;
        _columns = columns;
        _cells = cells;
    }

    /// <summary>"Funded by", "FundedBy" and "funded_by" all become "fundedby".</summary>
    public static string Normalize(string header)
    {
        var sb = new StringBuilder();
        foreach (var ch in header)
        {
            if (char.IsLetterOrDigit(ch)) sb.Append(char.ToLowerInvariant(ch));
        }

        return sb.ToString();
    }

    private InvalidDataException Err(string message) =>
        new($"{Source}, row {Number}: {message}");

    private string? Raw(string[] names, bool required)
    {
        foreach (var name in names)
        {
            if (_columns.TryGetValue(Normalize(name), out var index))
            {
                var value = index < _cells.Length ? _cells[index] : null;
                if (value is null && required) throw Err($"column '{names[0]}' is empty.");
                return value;
            }
        }

        if (required) throw Err($"column '{names[0]}' was not found in the file.");
        return null;
    }

    // ----- text -----
    public string Text(params string[] names) => Raw(names, true)!;
    public string? TextOpt(params string[] names) => Raw(names, false);

    // ----- numbers -----
    public decimal DecimalReq(params string[] names) => ParseDecimal(Raw(names, true)!, names[0]);

    public decimal? DecimalOpt(params string[] names)
    {
        var v = Raw(names, false);
        return v is null ? null : ParseDecimal(v, names[0]);
    }

    public double? DoubleOpt(params string[] names)
    {
        var v = Raw(names, false);
        if (v is null) return null;
        return double.TryParse(v, NumberStyles.Float, Inv, out var d)
            ? d
            : throw Err($"cannot read '{v}' as a number in column '{names[0]}'.");
    }

    public int IntReq(params string[] names)
    {
        var d = ParseDecimal(Raw(names, true)!, names[0]);
        if (d != decimal.Truncate(d)) throw Err($"'{d}' in column '{names[0]}' is not a whole number.");
        return (int)d;
    }

    private decimal ParseDecimal(string v, string column) =>
        decimal.TryParse(v, NumberStyles.Number, Inv, out var d)
            ? d
            : throw Err($"cannot read '{v}' as a number in column '{column}'.");

    // ----- flags (0/1) -----
    public bool BoolReq(params string[] names)
    {
        var v = Raw(names, true)!;
        switch (v.Trim().ToLowerInvariant())
        {
            case "1": case "1.0": case "true": case "yes": case "y": return true;
            case "0": case "0.0": case "false": case "no": case "n": return false;
            default: throw Err($"cannot read '{v}' as 0/1 in column '{names[0]}'.");
        }
    }

    // ----- dates -----
    public DateOnly DateReq(params string[] names) =>
        DateOnly.FromDateTime(ParseDateTime(Raw(names, true)!, names[0]));

    public DateTime DateTimeReq(params string[] names) => ParseDateTime(Raw(names, true)!, names[0]);

    public DateTime? DateTimeOpt(params string[] names)
    {
        var v = Raw(names, false);
        return v is null ? null : ParseDateTime(v, names[0]);
    }

    private DateTime ParseDateTime(string v, string column) =>
        DateTime.TryParseExact(v, DateTimeFormats, Inv, DateTimeStyles.None, out var d)
            ? d
            : throw Err($"cannot read '{v}' as a date in column '{column}'.");
}
