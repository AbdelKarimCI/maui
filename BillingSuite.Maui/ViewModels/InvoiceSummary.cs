using BillingSuite.Models;

namespace BillingSuite.ViewModels;

public sealed class InvoiceSummary
{
    public required Invoice Invoice { get; init; }
    public required Client Client { get; init; }
    public required decimal Total { get; init; }

    public string DisplayNumber => Invoice.Number;
    public string ClientName => Client.FullName;
    public DateTime IssueDate => Invoice.IssueDate;
    public string Status => Invoice.Status;
}
