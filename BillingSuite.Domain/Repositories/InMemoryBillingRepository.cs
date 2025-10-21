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

    public async Task<BillingSummary> GetSummaryAsync(CancellationToken cancellationToken = default)
    {
        await _mutex.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            var timestamp = DateTime.UtcNow;
            var invoices = _invoices.Values
                .Select(invoice => (invoice, total: ComputeTotal(invoice.Id)))
                .ToList();

            var totalInvoiced = invoices.Sum(item => item.total);
            var revenueThisMonth = invoices
                .Where(item => item.invoice.IssueDate.Year == timestamp.Year && item.invoice.IssueDate.Month == timestamp.Month)
                .Sum(item => item.total);
            var outstanding = invoices
                .Where(item => !IsPaidStatus(item.invoice.Status))
                .Sum(item => item.total);

            var draftInvoices = invoices.Count(item => IsDraftStatus(item.invoice.Status));
            var sentInvoices = invoices.Count(item => IsSentStatus(item.invoice.Status));
            var paidInvoices = invoices.Count(item => IsPaidStatus(item.invoice.Status));
            var overdueInvoices = invoices.Count(item => item.invoice.DueDate.Date < timestamp.Date && !IsPaidStatus(item.invoice.Status));
            var invoiceCount = invoices.Count;

            return new BillingSummary
            {
                ClientCount = _clients.Count,
                ProductCount = _products.Count,
                InvoiceCount = invoiceCount,
                TotalInvoiced = Math.Round(totalInvoiced, 2),
                RevenueThisMonth = Math.Round(revenueThisMonth, 2),
                OutstandingBalance = Math.Round(outstanding, 2),
                AverageInvoiceValue = invoiceCount == 0 ? 0m : Math.Round(totalInvoiced / invoiceCount, 2),
                DraftInvoices = draftInvoices,
                SentInvoices = sentInvoices,
                PaidInvoices = paidInvoices,
                OverdueInvoices = overdueInvoices,
                GeneratedAtUtc = timestamp
            };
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

    public async Task<InvoiceDetail?> GetInvoiceDetailAsync(int invoiceId, int detailId, CancellationToken cancellationToken = default)
    {
        await _mutex.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            if (_invoiceDetails.TryGetValue(invoiceId, out var details))
            {
                var detail = details.FirstOrDefault(item => item.Id == detailId);
                return detail is null ? null : CloneDetail(detail);
            }

            return null;
        }
        finally
        {
            _mutex.Release();
        }
    }

    public async Task<InvoiceDetail> SaveInvoiceDetailAsync(int invoiceId, InvoiceDetail detail, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(detail);

        await _mutex.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            if (!_invoices.ContainsKey(invoiceId))
            {
                throw new InvalidOperationException($"Facture introuvable (Id={invoiceId}).");
            }

            var now = DateTime.UtcNow;
            var storedDetail = UpsertInvoiceDetailUnsafe(invoiceId, detail, now);

            if (_invoices.TryGetValue(invoiceId, out var invoice))
            {
                invoice.UpdatedAt = now;
                invoice.TotalAmount = ComputeTotal(invoiceId);
            }

            return CloneDetail(storedDetail);
        }
        finally
        {
            _mutex.Release();
        }
    }

    public async Task DeleteInvoiceDetailAsync(int invoiceId, int detailId, CancellationToken cancellationToken = default)
    {
        await _mutex.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            if (_invoiceDetails.TryGetValue(invoiceId, out var details))
            {
                details.RemoveAll(detail => detail.Id == detailId);
                if (details.Count == 0)
                {
                    _invoiceDetails.TryRemove(invoiceId, out _);
                }
            }

            if (_invoices.TryGetValue(invoiceId, out var invoice))
            {
                invoice.UpdatedAt = DateTime.UtcNow;
                invoice.TotalAmount = ComputeTotal(invoiceId);
            }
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

            if (storedInvoice.Id != 0 && _invoices.TryGetValue(storedInvoice.Id, out var existingInvoice))
            {
                storedInvoice.CreatedAt = existingInvoice.CreatedAt;
            }
            else
            {
                storedInvoice.Id = ++_invoiceId;
                storedInvoice.CreatedAt = now;
            }

            storedInvoice.UpdatedAt = now;
            _invoices[storedInvoice.Id] = storedInvoice;

            var persistedDetailIds = new HashSet<int>();
            foreach (var detail in details)
            {
                var persisted = UpsertInvoiceDetailUnsafe(storedInvoice.Id, detail, now);
                persistedDetailIds.Add(persisted.Id);
            }

            if (persistedDetailIds.Count == 0)
            {
                throw new InvalidOperationException("Une facture doit contenir au moins une ligne de detail.");
            }

            if (_invoiceDetails.TryGetValue(storedInvoice.Id, out var currentDetails))
            {
                currentDetails.RemoveAll(detail => !persistedDetailIds.Contains(detail.Id));
                if (currentDetails.Count == 0)
                {
                    _invoiceDetails.TryRemove(storedInvoice.Id, out _);
                }
            }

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

    private InvoiceDetail UpsertInvoiceDetailUnsafe(int invoiceId, InvoiceDetail detail, DateTime timestamp)
    {
        if (!_products.ContainsKey(detail.ProductId))
        {
            throw new InvalidOperationException($"Produit introuvable (Id={detail.ProductId}).");
        }

        var list = _invoiceDetails.GetOrAdd(invoiceId, _ => new List<InvoiceDetail>());
        var stored = detail.Id == 0
            ? null
            : list.FirstOrDefault(item => item.Id == detail.Id);

        if (stored is null)
        {
            stored = new InvoiceDetail
            {
                Id = ++_invoiceDetailId,
                InvoiceId = invoiceId,
                CreatedAt = timestamp
            };
            list.Add(stored);
        }

        stored.InvoiceId = invoiceId;
        stored.ProductId = detail.ProductId;
        stored.Quantity = detail.Quantity;
        stored.UnitPrice = detail.UnitPrice;
        stored.Discount = detail.Discount;
        stored.UpdatedAt = timestamp;

        return stored;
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

    private static bool IsDraftStatus(string? status) =>
        ContainsKeyword(status, "draft", "brouillon");

    private static bool IsSentStatus(string? status) =>
        ContainsKeyword(status, "envoy", "sent");

    private static bool IsPaidStatus(string? status) =>
        ContainsKeyword(status, "pay");

    private static bool ContainsKeyword(string? status, params string[] keywords)
    {
        if (string.IsNullOrWhiteSpace(status))
        {
            return false;
        }

        foreach (var keyword in keywords)
        {
            if (status.IndexOf(keyword, StringComparison.InvariantCultureIgnoreCase) >= 0)
            {
                return true;
            }
        }

        return false;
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
