using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CsvDataLoadP41.Models;

public class ProductData
{
    [ForeignKey("Product")]
    [Key]
    public int ProductId { get; set; }
    public virtual Product Product { get; set; }

    public decimal DealerPrice { get; set; }
    public int QtyUt { get; set; }
    public int QtyKy { get; set; }
    public int? KitQty { get; set; }
    public bool Discontinue { get; set; }
    public bool NoExport { get; set; }
    public bool SpecialOrd { get; set; }
    public string? Note { get; set; }
    public decimal? RmatvPrice { get; set; }
    public decimal? DropshipFee { get; set; }
    public string? DropshipReason { get; set; }

    public DateTime UpdatedAt { get; set; } = DateTime.Now;
}
