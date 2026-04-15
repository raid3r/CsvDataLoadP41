using CsvHelper;
using CsvHelper.Configuration;
using System.Globalization;
using CsvDataLoadP41.CsvModels;
using CsvDataLoadP41.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

// Налаштування конфігурації для читання appsettings.json
var configuration = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .Build();

// Отримання строки підключення
var connectionString = configuration.GetConnectionString("DefaultConnection");

// Налаштування DbContext
var optionsBuilder = new DbContextOptionsBuilder<AutoPartsContext>();
optionsBuilder.UseSqlServer(connectionString);

using var dbContext = new AutoPartsContext(optionsBuilder.Options);


var filename = @"C:\Users\kvvkv\source\repos\CsvDataLoadP41\CsvDataLoadP41\Inventory_TIER_1_v2.csv";
var config = new CsvConfiguration(CultureInfo.InvariantCulture)
{
    HasHeaderRecord = true,
    MissingFieldFound = null,
    BadDataFound = null,
};

using var reader = new StreamReader(filename);
using var csv = new CsvReader(reader, config);
csv.Context.RegisterClassMap<CsvProductMap>();

foreach (var csvProduct in csv.GetRecords<CsvProduct>())
{

    
}







