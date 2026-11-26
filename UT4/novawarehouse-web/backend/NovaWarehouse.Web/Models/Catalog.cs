namespace NovaWarehouse.Web.Models;

public class Catalog
{

    public static readonly string[] Categories = ["Embalaje", "Herrajes", "Seguridad"];
    public static List<Product> Products { get; } =
        [
            new Product
        {
            Id = 1,
            Name = "Caja M",
            Category = "Embalaje",
            Price = 2.50m,
            Stock = 8
        },
        new Product
        {
            Id = 2,
            Name = "Caja L",
            Category = "Embalaje",
            Price = 3.10m,
            Stock = 120
        },
        new Product
        {
            Id = 3,
            Name = "Film para palés",
            Category = "Embalaje",
            Price = 12.50m,
            Stock = 30
        },
        new Product
        {
            Id = 4,
            Name = "Escuadra de acero",
            Category = "Herrajes",
            Price = 4.25m,
            Stock = 0
        },
        new Product
        {
            Id = 5,
            Name = "Casco de seguridad",
            Category = "Seguridad",
            Price = 18.90m,
            Stock = 15
        }
        ];

}