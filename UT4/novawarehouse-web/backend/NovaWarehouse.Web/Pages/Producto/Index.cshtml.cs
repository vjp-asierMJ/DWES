using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NovaWarehouse.Web.Models;
namespace NovaWarehouse.Web.Pages;

public class ProductoModel : PageModel
{
    private const decimal VatRate = 0.21m;

    public Product? Product { get; private set; }
    public decimal PriceWithVat { get; private set; }

    public IActionResult OnGet(int id)
    {
        var product = Catalog.FindById(id);
        if (product is null)
        {
            return NotFound();
        }
        Product = product;

        PriceWithVat = Product.Price * (1 + VatRate);

        return Page();
    }
}