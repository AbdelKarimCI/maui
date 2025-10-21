using BillingSuite.Models;

namespace BillingSuite.Domain.Abstractions;

public interface IBillingRepository
{
    Task<IReadOnlyList<Client>> GetClientsAsync(string? search = null, CancellationToken cancellationToken = default);
    Task<Client?> GetClientAsync(int id, CancellationToken cancellationToken = default);
    Task<Client> SaveClientAsync(Client client, CancellationToken cancellationToken = default);
    Task DeleteClientAsync(int id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Product>> GetProductsAsync(string? search = null, CancellationToken cancellationToken = default);
    Task<Product?> GetProductAsync(int id, CancellationToken cancellationToken = default);
    Task<Product> SaveProductAsync(Product product, CancellationToken cancellationToken = default);
    Task DeleteProductAsync(int id, CancellationToken cancellationToken = default);

    Task<BillingSummary> GetSummaryAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Invoice>> GetInvoicesAsync(bool includeDetails = false, CancellationToken cancellationToken = default);
    Task<Invoice?> GetInvoiceAsync(int id, bool includeDetails = false, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<InvoiceDetail>> GetInvoiceDetailsAsync(int invoiceId, CancellationToken cancellationToken = default);
    Task<InvoiceDetail?> GetInvoiceDetailAsync(int invoiceId, int detailId, CancellationToken cancellationToken = default);
    Task<InvoiceDetail> SaveInvoiceDetailAsync(int invoiceId, InvoiceDetail detail, CancellationToken cancellationToken = default);
    Task DeleteInvoiceDetailAsync(int invoiceId, int detailId, CancellationToken cancellationToken = default);
    Task<Invoice> SaveInvoiceAsync(Invoice invoice, IEnumerable<InvoiceDetail> details, CancellationToken cancellationToken = default);
    Task DeleteInvoiceAsync(int id, CancellationToken cancellationToken = default);
}
