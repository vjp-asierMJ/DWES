using Microsoft.AspNetCore.Mvc.RazorPages;
using NovaWarehouse.Web.Models;
namespace NovaWarehouse.Web.Pages;

public class EtiquetaModel : PageModel
{

    public Product Product { get; private set; } = new Product()
    {
        Name = "Producto NO ENCONTRADO",
        Price = 2.50m,
        Stock = 0

    };
    public string CustomerName {get; private set;}

    public void OnGet(int id)
    {
        CustomerName = Request.Query["cname"];

        var product = Catalog.FindById(id);
        if (product != null)
        {
            Product = product;
        }
    }
}
