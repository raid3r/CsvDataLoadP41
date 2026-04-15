using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CsvDataLoadP41.Models;

public class Product
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Sku { get; set; }
    public string? Upc { get; set; }
    public string? ManufacturerId { get; set; }
    public decimal Msrp { get; set; }
    public decimal? Weight { get; set; }
    public decimal? Depth { get; set; }
    public decimal? Height { get; set; }
    public decimal? Width { get; set; }
    public string? Picture { get; set; }
    public virtual Brand Brand { get; set; }
    public string? Color { get; set; }
    public string? Size { get; set; }
    public bool Oversize { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public virtual ProductData ProductData { get; set; }
}
