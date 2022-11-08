using SQLite;

namespace BillingSuite.Models;

[Table("invoices")]
public class Invoice : BaseEntity
{
    [Indexed(Name = "idx_invoices_number", Unique = true)]
    public string Number { get; set; } = string.Empty;

    public int ClientId { get; set; }

    public DateTime IssueDate { get; set; } = DateTime.Today;

    public DateTime DueDate { get; set; } = DateTime.Today.AddDays(30);

    public string Status { get; set; } = "Draft";

    public string Notes { get; set; } = string.Empty;

    [Ignore]
    public decimal TotalAmount { get; set; }
}
