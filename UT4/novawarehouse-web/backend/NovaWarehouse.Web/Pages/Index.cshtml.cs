using Microsoft.AspNetCore.Mvc.RazorPages;
using NovaWarehouse.Web.Models;

namespace NovaWarehouse.Web.Pages;

public class IndexModel : PageModel
{
    public int ProductCount { get; private set; }
    public int LowStockCount { get; private set; }
    
    public int OutOfStockCount { get; private set; }
    public void OnGet()
    {
        ProductCount = Catalog.CountProducts();
        LowStockCount = Catalog.CountByLevel(StockLevel.Low);
        OutOfStockCount = Catalog.CountByLevel(StockLevel.OutOfStock);
    }
}
