using SQLite;

namespace BillingSuite.Models;

[Table("products")]
public class Product : BaseEntity
{
    [Indexed(Name = "idx_products_sku", Unique = true)]
    public string Sku { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public decimal UnitPrice { get; set; }
}
