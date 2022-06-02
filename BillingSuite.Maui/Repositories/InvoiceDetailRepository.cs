using BillingSuite.Models;
using BillingSuite.Services;

namespace BillingSuite.Repositories;

public class InvoiceDetailRepository : RepositoryBase<InvoiceDetail>
{
    private readonly DatabaseService _databaseService;

    public InvoiceDetailRepository(DatabaseService databaseService) : base(databaseService)
    {
        _databaseService = databaseService;
    }

    public async Task<IReadOnlyList<InvoiceDetail>> GetForInvoiceAsync(int invoiceId)
    {
        var connection = await _databaseService.GetConnectionAsync().ConfigureAwait(false);
        return await connection.Table<InvoiceDetail>()
            .Where(detail => detail.InvoiceId == invoiceId)
            .ToListAsync()
            .ConfigureAwait(false);
    }
}
