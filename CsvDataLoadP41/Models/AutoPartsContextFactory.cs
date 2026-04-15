using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace CsvDataLoadP41.Models;

public class AutoPartsContextFactory : IDesignTimeDbContextFactory<AutoPartsContext>
{
    public AutoPartsContext CreateDbContext(string[] args)
    {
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

        return new AutoPartsContext(optionsBuilder.Options);
    }
}
