using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CsvHelper;
using CsvHelper.Configuration;
using CsvHelper.TypeConversion;

namespace CsvDataLoadP41.CsvModels;

/*
 * Class for csv row data. The properties of this class should match the columns in the csv file.
 * 
 * 
 * PRODNO,UPC,MF_ID,MSRP,DEALER_PRICE,NAME,QTY_UT,QTY_KY,KIT_QTY,WEIGHT,DEPTH,HEIGHT,WIDTH,DISCONTINUE,PICTURE,BRAND,COLOR,SIZE,ORMD,NO_EXPORT,SPECIAL_ORD,OVERSIZE,NOTE,RMATV_PRICE,DROPSHIP_FEE,DROPSHIP_REASON
1070680008,,15-055,84.95,61.58,Works Connection Aluminum Frame Guards,1,1,,0.754,12.25,11.25,1.00,,https://images.rockymountainatvmc.com/images/prod/400/w/wor_18_alu_fra_gua-1070680008.jpg,Works Connection,,,N,N,N,N,,79.95,10.00,Standard
1028780023,,10-216,97.95,65.38,Works Connection MX Skid Plate,0,0,,5.57,6.00,20.00,9.00,,https://images.rockymountainatvmc.com/images/prod/400/w/wor_07_341186.jpg,Works Connection,,,N,N,N,N,,89.88,10.00,Standard
1045430001,840655006619,303,18.14,11.47,EBC Brake Shoe - Organic,1,2,,0.52,8.25,1.75,7.00,,https://images.rockymountainatvmc.com/images/prod/400/e/ebc_19_bra_sho_org-1045430001.jpg,EBC,,,N,N,N,N,,17.23,10.00,Standard
1045430002,840655006633,304,18.14,11.47,EBC Brake Shoe - Organic,8,10+,,0.490,5.25,1.25,5.00,,https://images.rockymountainatvmc.com/images/prod/400/e/ebc_19_bra_sho_org-1045430002.jpg,EBC,,,N,N,N,N,,17.23,10.00,Standard
 * 
 * 
 */
public class CsvProduct
{
    public string ProductName { get; set; }
    public string ProductNumber { get; set; }
    public string? Upc { get; set; }
    public string? ManufacturerId { get; set; }
    public decimal Msrp { get; set; }
    public decimal DealerPrice { get; set; }
    public int QtyUt { get; set; }
    public int QtyKy { get; set; } 
    public int? KitQty { get; set; }
    public decimal? Weight { get; set; }
    public decimal? Depth { get; set; }
    public decimal? Height { get; set; }
    public decimal? Width { get; set; }
    public bool Discontinue { get; set; }
    public string? Picture { get; set; }
    public string Brand { get; set; }
    public string? Color { get; set; }
    public string? Size { get; set; }
    public bool Ormd { get; set; }
    public bool NoExport { get; set; }
    public bool SpecialOrd { get; set; }
    public bool Oversize { get; set; }
    public string? Note { get; set; }
    public decimal? RmatvPrice { get; set; }
    public decimal? DropshipFee { get; set; }
    public string? DropshipReason { get; set; }
}

public class YesNoBooleanConverter : DefaultTypeConverter
{
    public override object ConvertFromString(string text, IReaderRow row, MemberMapData memberMapData)
    {
        if (string.IsNullOrWhiteSpace(text))
            return false;
            
        var upperText = text.Trim().ToUpper();
        return upperText == "Y" || upperText == "YES" || upperText == "1";
    }

    public override string ConvertToString(object value, IWriterRow row, MemberMapData memberMapData)
    {
        if (value is bool boolValue)
            return boolValue ? "Y" : "N";
        return "N";
    }
}

public class IntOrTenPlusConverter : DefaultTypeConverter
{
    public override object ConvertFromString(string text, IReaderRow row, MemberMapData memberMapData)
    {
        if (string.IsNullOrWhiteSpace(text))
            return 0;
            
        var trimmedText = text.Trim();
        
        // Якщо значення "10+" або подібне, повертаємо число без '+'
        if (trimmedText.EndsWith("+"))
        {
            var numberPart = trimmedText.TrimEnd('+');
            if (int.TryParse(numberPart, out int result))
                return result;
        }
        
        // Спроба конвертувати як звичайне ціле число
        if (int.TryParse(trimmedText, out int value))
            return value;
            
        // Якщо не вдалося конвертувати, повертаємо 0
        return 0;
    }

    public override string ConvertToString(object value, IWriterRow row, MemberMapData memberMapData)
    {
        if (value is int intValue)
            return intValue.ToString();
        return "0";
    }
}

public class  CsvProductMap: ClassMap<CsvProduct>
{
    // PRODNO,UPC,MF_ID,MSRP,DEALER_PRICE,NAME,QTY_UT,QTY_KY,KIT_QTY,WEIGHT,DEPTH,HEIGHT,WIDTH,DISCONTINUE,PICTURE,BRAND,COLOR,SIZE,ORMD,NO_EXPORT,SPECIAL_ORD,OVERSIZE,NOTE,RMATV_PRICE,DROPSHIP_FEE,DROPSHIP_REASON
    public CsvProductMap()
    {
        Map(m => m.ProductNumber).Name("PRODNO");
        Map(m => m.Upc).Name("UPC");
        Map(m => m.ManufacturerId).Name("MF_ID");
        Map(m => m.Msrp).Name("MSRP");
        Map(m => m.DealerPrice).Name("DEALER_PRICE");
        Map(m => m.ProductName).Name("NAME");
        Map(m => m.QtyUt).Name("QTY_UT").TypeConverter<IntOrTenPlusConverter>();
        Map(m => m.QtyKy).Name("QTY_KY").TypeConverter<IntOrTenPlusConverter>();
        Map(m => m.KitQty).Name("KIT_QTY").TypeConverter<IntOrTenPlusConverter>();
        Map(m => m.Weight).Name("WEIGHT");
        Map(m => m.Depth).Name("DEPTH");
        Map(m => m.Height).Name("HEIGHT");
        Map(m => m.Width).Name("WIDTH");
        
        Map(m => m.Discontinue).Name("DISCONTINUE").TypeConverter<YesNoBooleanConverter>();
        Map(m => m.Picture).Name("PICTURE");
        Map(m => m.Brand).Name("BRAND");
        Map(m => m.Color).Name("COLOR");
        Map(m => m.Size).Name("SIZE");

        Map(m => m.Ormd).Name("ORMD").TypeConverter<YesNoBooleanConverter>();
        Map(m => m.NoExport).Name("NO_EXPORT").TypeConverter<YesNoBooleanConverter>();
        Map(m => m.SpecialOrd).Name("SPECIAL_ORD").TypeConverter<YesNoBooleanConverter>();
        Map(m => m.Oversize).Name("OVERSIZE").TypeConverter<YesNoBooleanConverter>();

        Map(m => m.Note).Name("NOTE");
        Map(m => m.RmatvPrice).Name("RMATV_PRICE");
        Map(m => m.DropshipFee).Name("DROPSHIP_FEE");
        Map(m => m.DropshipReason).Name("DROPSHIP_REASON");
    }
}
