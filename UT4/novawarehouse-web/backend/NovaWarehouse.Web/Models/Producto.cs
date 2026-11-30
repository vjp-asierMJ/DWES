namespace NovaWarehouse.Web.Models;

public class Product
{
    private const int LowStockThreshold = 10;
    
    public int Id { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
    public string Category { get; set; }
    public int Stock { get; set; }

    public StockLevel Level => Stock switch
    {
        0 => StockLevel.OutOfStock,
        < LowStockThreshold => StockLevel.Low,
        _ => StockLevel.Normal
    };


}

