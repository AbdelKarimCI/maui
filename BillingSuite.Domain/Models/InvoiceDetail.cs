using SQLite;

namespace BillingSuite.Models;

[Table("invoice_details")]
public class InvoiceDetail : BaseEntity
{
    public int InvoiceId { get; set; }

    public int ProductId { get; set; }

    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public decimal Discount { get; set; }

    [Ignore]
    public decimal LineTotal => Math.Round(Quantity * UnitPrice - Discount, 2);
}
