using Microsoft.AspNetCore.Mvc.RazorPages;
using NovaWarehouse.Web.Models;
namespace NovaWarehouse.Web.Pages;

public class ProductoModel : PageModel
{
    private const decimal VatRate = 0.21m;

    public Product Product { get; private set; } = new Product()
    {
        Name = "Producto FAKE",
        Price = 2.50m,
        Stock = 0

    };
    public decimal PriceWithVat { get; private set; }
    // public void OnGet()
    // {
    //     string? text = Request.Query["id"];
    //     if (int.TryParse(text, out int identificador))
    //     {
    //         var product = Catalog.FindById(identificador);
    //         if(product != null)
    //         {
    //             Product = product;
    //         }
    //     }


    //     PriceWithVat = Product.Price * (1 + VatRate);
    // }

       public void OnGet(int id)
    {  
            var product = Catalog.FindById(id);
            if(product != null)
            {
                Product = product;
            }

        PriceWithVat = Product.Price * (1 + VatRate);
    }
}