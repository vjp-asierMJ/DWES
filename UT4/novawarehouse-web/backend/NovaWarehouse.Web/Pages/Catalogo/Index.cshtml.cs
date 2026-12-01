using Microsoft.AspNetCore.Mvc.RazorPages;
using NovaWarehouse.Web.Models;

public class CatalogoModel : PageModel
{
    public List<Product> Products { get; private set; } = [];
    public decimal TotalValue { get; private set; }

    public Dictionary<string, int> CountByCategory { get; private set; } = [];
    public void OnGet()
    {
        Products = Catalog.Products;
        TotalValue = Catalog.TotalValue();

        CountByCategory = 
        Products.GroupBy(p => p.Category).ToDictionary(g => g.Key, g => g.Count());
    }
}
