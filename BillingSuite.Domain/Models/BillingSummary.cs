using System;

namespace BillingSuite.Models;

/// <summary>
/// Aggregated billing metrics used to feed dashboards across the suite.
/// </summary>
public sealed record BillingSummary
{
    public required int ClientCount { get; init; }

    public required int ProductCount { get; init; }

    public required int InvoiceCount { get; init; }

    public required decimal TotalInvoiced { get; init; }

    public required decimal RevenueThisMonth { get; init; }

    public required decimal OutstandingBalance { get; init; }

    public required decimal AverageInvoiceValue { get; init; }

    public required int DraftInvoices { get; init; }

    public required int SentInvoices { get; init; }

    public required int PaidInvoices { get; init; }

    public required int OverdueInvoices { get; init; }

    public required DateTime GeneratedAtUtc { get; init; }
}
