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

var startTime = DateTime.Now;
Console.WriteLine($"{DateTime.Now.ToString("HH:mm:ss")}: Починаємо обробку CSV файлу...");

var brandsCache = new Dictionary<string, Brand>();

var count = 0;

foreach (var csvProduct in csv.GetRecords<CsvProduct>())
{
    // Перевірка чи бренд вже існує в кеші
    if (!brandsCache.TryGetValue(csvProduct.Brand, out var brand))
    {
        // Перевірка чи бренд вже існує в базі даних
        brand = dbContext.Brands.FirstOrDefault(b => b.Name == csvProduct.Brand);
        if (brand == null)
        {
            // якщо бренд не існує, створюємо новий
            brand = new Brand { Name = csvProduct.Brand };
            dbContext.Brands.Add(brand);
        }
        // Додаємо бренд в кеш
        brandsCache[csvProduct.Brand] = brand;
    }
    // якщо бренд існує, використовуємо його

    

    Console.WriteLine($"{DateTime.Now.ToString("HH:mm:ss")}: Обробляємо продукт {csvProduct.ProductNumber} - {csvProduct.ProductName}");
    // Шукаємо продукт за SKU
    var product = dbContext.Products
        .Include(p => p.ProductData) // Завантажуємо пов'язані дані ProductData
        .FirstOrDefault(p => p.Sku == csvProduct.ProductNumber);
    // якщо продукт не існує, створюємо новий та ProductData
    if (product == null)
    {
        product = new Product
        {
            Title = csvProduct.ProductName,
            Sku = csvProduct.ProductNumber,
            Upc = csvProduct.Upc,
            ManufacturerId = csvProduct.ManufacturerId,
            Msrp = csvProduct.Msrp,
            Weight = csvProduct.Weight,
            Depth = csvProduct.Depth,
            Height = csvProduct.Height,
            Width = csvProduct.Width,
            Picture = csvProduct.Picture,
            Brand = brand, // Встановлюємо зв'язок з брендом
            Color = csvProduct.Color,
            Size = csvProduct.Size,
            Oversize = csvProduct.Oversize,
            CreatedAt = DateTime.Now,
            ProductData = new ProductData
            {
                DealerPrice = csvProduct.DealerPrice,
                QtyUt = csvProduct.QtyUt,
                QtyKy = csvProduct.QtyKy,
                KitQty = csvProduct.KitQty,
                Discontinue = csvProduct.Discontinue,
                //Ormd = csvProduct.Ormd,
                NoExport = csvProduct.NoExport,
                SpecialOrd = csvProduct.SpecialOrd,
                Note = csvProduct.Note,
                RmatvPrice = csvProduct.RmatvPrice,
                DropshipFee = csvProduct.DropshipFee,
                DropshipReason = csvProduct.DropshipReason,
                UpdatedAt = DateTime.Now
            }
        };
        dbContext.Products.Add(product);
    } else
    {
        // якщо продукт існує, оновлюємо його та ProductData
        var data = product.ProductData;
        data.DealerPrice = csvProduct.DealerPrice;
        data.QtyUt = csvProduct.QtyUt;
        data.QtyKy = csvProduct.QtyKy;
        data.KitQty = csvProduct.KitQty;
        data.Discontinue = csvProduct.Discontinue;
        //data.Ormd = csvProduct.Ormd;
        data.NoExport = csvProduct.NoExport;
        data.SpecialOrd = csvProduct.SpecialOrd;
        data.Note = csvProduct.Note;
        data.RmatvPrice = csvProduct.RmatvPrice;
        data.DropshipFee = csvProduct.DropshipFee;
        data.DropshipReason = csvProduct.DropshipReason;
        data.UpdatedAt = DateTime.Now;
    }

    // Зберігаємо зміни в базі даних
    count++;
    if (count % 1000 == 0)
    {
        Console.WriteLine($"{DateTime.Now.ToString("HH:mm:ss")}: Збереження змін після обробки {count} продуктів...");
        dbContext.SaveChanges();
        //dbContext.ChangeTracker.Clear(); // Очищуємо трекер змін для зменшення використання пам'яті
        dbContext.ChangeTracker.Entries()
            .Where(e => e.Entity is Product || e.Entity is ProductData)
            .Where(e => e.State == EntityState.Added || e.State == EntityState.Modified)
            .ToList()
            .ForEach(e => e.State = EntityState.Detached);
    }
}

dbContext.SaveChanges();
Console.WriteLine($"{DateTime.Now.ToString("HH:mm:ss")}: Обробка CSV файлу завершена.");
var endTime = DateTime.Now;
var duration = endTime - startTime;
Console.WriteLine($"Загальний час виконання: {duration.TotalSeconds} секунд.");





