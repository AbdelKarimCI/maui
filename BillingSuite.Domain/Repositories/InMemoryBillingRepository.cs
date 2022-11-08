using System.Collections.Concurrent;
using BillingSuite.Domain.Abstractions;
using BillingSuite.Domain.SampleData;
using BillingSuite.Models;

namespace BillingSuite.Domain.Repositories;

/// <summary>
/// Implementation en memoire d'un depot de facturation complet.
/// Ideale pour les scenarios de demonstration et les tests automatises.
/// </summary>
public sealed class InMemoryBillingRepository : IBillingRepository
{
    private readonly SemaphoreSlim _mutex = new(1, 1);
    private readonly ConcurrentDictionary<int, Client> _clients = new();
    private readonly ConcurrentDictionary<int, Product> _products = new();
    private readonly ConcurrentDictionary<int, Invoice> _invoices = new();
    private readonly ConcurrentDictionary<int, List<InvoiceDetail>> _invoiceDetails = new();

    private int _clientId;
    private int _productId;
    private int _invoiceId;
    private int _invoiceDetailId;

    public InMemoryBillingRepository(bool seedWithSampleData = true)
    {
        if (seedWithSampleData)
        {
            Seed();
        }
    }

    public async Task<IReadOnlyList<Client>> GetClientsAsync(string? search = null, CancellationToken cancellationToken = default)
    {
        await _mutex.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            var query = _clients.Values.AsEnumerable();
            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(client =>
                    MatchesSearch(client.FullName, search!) ||
                    MatchesSearch(client.Email, search!) ||
                    MatchesSearch(client.Phone, search!));
            }

            return query
                .OrderBy(client => client.FullName, StringComparer.InvariantCultureIgnoreCase)
                .Select(CloneClient)
                .ToList();
        }
        finally
        {
            _mutex.Release();
        }
    }

    public async Task<Client?> GetClientAsync(int id, CancellationToken cancellationToken = default)
    {
        await _mutex.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            return _clients.TryGetValue(id, out var client) ? CloneClient(client) : null;
        }
        finally
        {
            _mutex.Release();
        }
    }

    public async Task<Client> SaveClientAsync(Client client, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(client);

        await _mutex.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            var stored = CloneClient(client);
            var now = DateTime.UtcNow;

            if (stored.Id == 0 || !_clients.ContainsKey(stored.Id))
            {
                stored.Id = ++_clientId;
                stored.CreatedAt = now;
            }

            stored.UpdatedAt = now;
            _clients[stored.Id] = stored;
            return CloneClient(stored);
        }
        finally
        {
            _mutex.Release();
        }
    }

    public async Task DeleteClientAsync(int id, CancellationToken cancellationToken = default)
    {
        await _mutex.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            _clients.TryRemove(id, out _);
            var invoiceIds = _invoices.Values
                .Where(invoice => invoice.ClientId == id)
                .Select(invoice => invoice.Id)
                .ToList();

            foreach (var invoiceId in invoiceIds)
            {
                _invoices.TryRemove(invoiceId, out _);
                _invoiceDetails.TryRemove(invoiceId, out _);
            }
        }
        finally
        {
            _mutex.Release();
        }
    }

    public async Task<IReadOnlyList<Product>> GetProductsAsync(string? search = null, CancellationToken cancellationToken = default)
    {
        await _mutex.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            var query = _products.Values.AsEnumerable();
            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(product =>
                    MatchesSearch(product.Name, search!) ||
                    MatchesSearch(product.Description, search!) ||
                    MatchesSearch(product.Sku, search!));
            }

            return query
                .OrderBy(product => product.Name, StringComparer.InvariantCultureIgnoreCase)
                .Select(CloneProduct)
                .ToList();
        }
        finally
        {
            _mutex.Release();
        }
    }

    public async Task<Product?> GetProductAsync(int id, CancellationToken cancellationToken = default)
    {
        await _mutex.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            return _products.TryGetValue(id, out var product) ? CloneProduct(product) : null;
        }
        finally
        {
            _mutex.Release();
        }
    }

    public async Task<Product> SaveProductAsync(Product product, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(product);

        await _mutex.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            var stored = CloneProduct(product);
            var now = DateTime.UtcNow;

            if (stored.Id == 0 || !_products.ContainsKey(stored.Id))
            {
                stored.Id = ++_productId;
                stored.CreatedAt = now;
            }

            stored.UpdatedAt = now;
            _products[stored.Id] = stored;
            return CloneProduct(stored);
        }
        finally
        {
            _mutex.Release();
        }
    }

    public async Task DeleteProductAsync(int id, CancellationToken cancellationToken = default)
    {
        await _mutex.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            _products.TryRemove(id, out _);
            foreach (var details in _invoiceDetails.Values)
            {
                details.RemoveAll(detail => detail.ProductId == id);
            }
        }
        finally
        {
            _mutex.Release();
        }
    }

    public async Task<IReadOnlyList<Invoice>> GetInvoicesAsync(bool includeDetails = false, CancellationToken cancellationToken = default)
    {
        await _mutex.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            return _invoices.Values
                .OrderByDescending(invoice => invoice.IssueDate)
                .Select(invoice => CloneInvoice(invoice, ComputeTotal(invoice.Id)))
                .ToList();
        }
        finally
        {
            _mutex.Release();
        }
    }

    public async Task<Invoice?> GetInvoiceAsync(int id, bool includeDetails = false, CancellationToken cancellationToken = default)
    {
        await _mutex.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            return _invoices.TryGetValue(id, out var invoice)
                ? CloneInvoice(invoice, ComputeTotal(id))
                : null;
        }
        finally
        {
            _mutex.Release();
        }
    }

    public async Task<IReadOnlyList<InvoiceDetail>> GetInvoiceDetailsAsync(int invoiceId, CancellationToken cancellationToken = default)
    {
        await _mutex.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            if (!_invoiceDetails.TryGetValue(invoiceId, out var details))
            {
                return Array.Empty<InvoiceDetail>();
            }

            return details.Select(CloneDetail).ToList();
        }
        finally
        {
            _mutex.Release();
        }
    }

    public async Task<Invoice> SaveInvoiceAsync(Invoice invoice, IEnumerable<InvoiceDetail> details, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        ArgumentNullException.ThrowIfNull(details);

        await _mutex.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            if (!_clients.ContainsKey(invoice.ClientId))
            {
                throw new InvalidOperationException($"Client introuvable (Id={invoice.ClientId}).");
            }

            var storedInvoice = CloneInvoice(invoice, invoice.TotalAmount);
            var now = DateTime.UtcNow;
            if (storedInvoice.Id == 0 || !_invoices.ContainsKey(storedInvoice.Id))
            {
                storedInvoice.Id = ++_invoiceId;
                storedInvoice.CreatedAt = now;
            }

            storedInvoice.UpdatedAt = now;

            var normalizedDetails = details.Select(CloneDetail).ToList();
            foreach (var detail in normalizedDetails)
            {
                if (!_products.ContainsKey(detail.ProductId))
                {
                    throw new InvalidOperationException($"Produit introuvable (Id={detail.ProductId}).");
                }

                if (detail.Id == 0 || !_invoiceDetails.TryGetValue(storedInvoice.Id, out var existingList) || existingList.All(d => d.Id != detail.Id))
                {
                    detail.Id = ++_invoiceDetailId;
                    detail.CreatedAt = now;
                }

                detail.InvoiceId = storedInvoice.Id;
                detail.UpdatedAt = now;
            }

            _invoices[storedInvoice.Id] = storedInvoice;
            _invoiceDetails[storedInvoice.Id] = normalizedDetails;
            storedInvoice.TotalAmount = ComputeTotal(storedInvoice.Id);

            return CloneInvoice(storedInvoice, storedInvoice.TotalAmount);
        }
        finally
        {
            _mutex.Release();
        }
    }

    public async Task DeleteInvoiceAsync(int id, CancellationToken cancellationToken = default)
    {
        await _mutex.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            _invoices.TryRemove(id, out _);
            _invoiceDetails.TryRemove(id, out _);
        }
        finally
        {
            _mutex.Release();
        }
    }

    private void Seed()
    {
        _clients.Clear();
        _products.Clear();
        _invoices.Clear();
        _invoiceDetails.Clear();
        _clientId = _productId = _invoiceId = _invoiceDetailId = 0;

        foreach (var client in BillingSeed.Clients)
        {
            var cloned = CloneClient(client);
            cloned.Id = ++_clientId;
            cloned.CreatedAt = DateTime.UtcNow;
            cloned.UpdatedAt = cloned.CreatedAt;
            _clients[cloned.Id] = cloned;
        }

        foreach (var product in BillingSeed.Products)
        {
            var cloned = CloneProduct(product);
            cloned.Id = ++_productId;
            cloned.CreatedAt = DateTime.UtcNow;
            cloned.UpdatedAt = cloned.CreatedAt;
            _products[cloned.Id] = cloned;
        }

        if (_clients.IsEmpty || _products.Count < 2)
        {
            return;
        }

        var baseInvoice = BillingSeed.BuildSampleInvoice();
        baseInvoice.ClientId = _clients.Values.OrderBy(client => client.Id).First().Id;
        baseInvoice.Id = ++_invoiceId;
        baseInvoice.CreatedAt = DateTime.UtcNow;
        baseInvoice.UpdatedAt = baseInvoice.CreatedAt;

        var detailSet = BillingSeed.BuildInvoiceDetails(baseInvoice, _products.Values.OrderBy(product => product.Id).Take(2).ToList());
        var storedDetails = new List<InvoiceDetail>();
        foreach (var detail in detailSet)
        {
            var clonedDetail = CloneDetail(detail);
            clonedDetail.Id = ++_invoiceDetailId;
            clonedDetail.InvoiceId = baseInvoice.Id;
            clonedDetail.CreatedAt = DateTime.UtcNow;
            clonedDetail.UpdatedAt = clonedDetail.CreatedAt;
            storedDetails.Add(clonedDetail);
        }

        _invoiceDetails[baseInvoice.Id] = storedDetails;
        baseInvoice.TotalAmount = ComputeTotal(baseInvoice.Id);
        _invoices[baseInvoice.Id] = baseInvoice;
    }

    private decimal ComputeTotal(int invoiceId)
    {
        if (!_invoiceDetails.TryGetValue(invoiceId, out var details) || details.Count == 0)
        {
            return 0m;
        }

        return Math.Round(details.Sum(detail => detail.LineTotal), 2);
    }

    private static bool MatchesSearch(string? candidate, string search) =>
        !string.IsNullOrWhiteSpace(candidate) &&
        candidate.IndexOf(search, StringComparison.InvariantCultureIgnoreCase) >= 0;

    private static Client CloneClient(Client client) => new()
    {
        Id = client.Id,
        FullName = client.FullName,
        Email = client.Email,
        Phone = client.Phone,
        Address = client.Address,
        CreatedAt = client.CreatedAt,
        UpdatedAt = client.UpdatedAt
    };

    private static Product CloneProduct(Product product) => new()
    {
        Id = product.Id,
        Sku = product.Sku,
        Name = product.Name,
        Description = product.Description,
        UnitPrice = product.UnitPrice,
        CreatedAt = product.CreatedAt,
        UpdatedAt = product.UpdatedAt
    };

    private static Invoice CloneInvoice(Invoice invoice, decimal totalAmount) => new()
    {
        Id = invoice.Id,
        ClientId = invoice.ClientId,
        Number = invoice.Number,
        IssueDate = invoice.IssueDate,
        DueDate = invoice.DueDate,
        Status = invoice.Status,
        Notes = invoice.Notes,
        TotalAmount = totalAmount,
        CreatedAt = invoice.CreatedAt,
        UpdatedAt = invoice.UpdatedAt
    };

    private static InvoiceDetail CloneDetail(InvoiceDetail detail) => new()
    {
        Id = detail.Id,
        InvoiceId = detail.InvoiceId,
        ProductId = detail.ProductId,
        Quantity = detail.Quantity,
        UnitPrice = detail.UnitPrice,
        Discount = detail.Discount,
        CreatedAt = detail.CreatedAt,
        UpdatedAt = detail.UpdatedAt
    };
}
