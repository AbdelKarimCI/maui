using BillingSuite.Models;
using BillingSuite.Services;
using SQLite;
using System.Linq;

namespace BillingSuite.Repositories;

public class InvoiceRepository : RepositoryBase<Invoice>
{
    private readonly DatabaseService _databaseService;

    public InvoiceRepository(DatabaseService databaseService) : base(databaseService)
    {
        _databaseService = databaseService;
    }

    public async Task<IReadOnlyList<Invoice>> GetWithTotalsAsync()
    {
        var connection = await _databaseService.GetConnectionAsync().ConfigureAwait(false);
        var invoices = await connection.Table<Invoice>().OrderByDescending(invoice => invoice.IssueDate).ToListAsync().ConfigureAwait(false);
        foreach (var invoice in invoices)
        {
            invoice.TotalAmount = await GetTotalAsync(invoice.Id).ConfigureAwait(false);
        }

        return invoices;
    }

    public async Task<Invoice?> GetCompleteAsync(int id)
    {
        var connection = await _databaseService.GetConnectionAsync().ConfigureAwait(false);
        var invoice = await connection.FindAsync<Invoice>(id).ConfigureAwait(false);
        if (invoice != null)
        {
            invoice.TotalAmount = await GetTotalAsync(invoice.Id).ConfigureAwait(false);
        }

        return invoice;
    }

    public async Task<string> GenerateNextInvoiceNumberAsync()
    {
        var todayPrefix = $"FAC-{DateTime.UtcNow:yyyyMMdd}-";
        var connection = await _databaseService.GetConnectionAsync().ConfigureAwait(false);
        var lastInvoice = (await connection.Table<Invoice>()
            .Where(i => i.Number.StartsWith(todayPrefix))
            .OrderByDescending(i => i.Number)
            .FirstOrDefaultAsync()
            .ConfigureAwait(false));

        var next = 1;
        if (lastInvoice != null && int.TryParse(lastInvoice.Number.Split('-').Last(), out var parsed))
        {
            next = parsed + 1;
        }

        return $"{todayPrefix}{next:000}";
    }

    public async Task<decimal> GetTotalAsync(int invoiceId)
    {
        var connection = await _databaseService.GetConnectionAsync().ConfigureAwait(false);
        var details = await connection.Table<InvoiceDetail>()
            .Where(detail => detail.InvoiceId == invoiceId)
            .ToListAsync()
            .ConfigureAwait(false);

        return Math.Round(details.Sum(detail => detail.LineTotal), 2);
    }
}
