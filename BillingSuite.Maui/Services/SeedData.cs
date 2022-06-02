using BillingSuite.Models;
using SQLite;
using System.Linq;

namespace BillingSuite.Services;

public static class SeedData
{
    private static readonly Client[] Clients =
    [
        new Client { FullName = "Jean Dupont", Email = "jean.dupont@example.com", Phone = "+33 1 55 22 11 00", Address = "10 Rue de la Paix, Paris" },
        new Client { FullName = "Sophie Martin", Email = "sophie.martin@example.com", Phone = "+33 4 72 33 44 55", Address = "12 Avenue des Alpes, Lyon" }
    ];

    private static readonly Product[] Products =
    [
        new Product { Sku = "SRV-001", Name = "Consultation strategique", Description = "Session de conseil de 2 heures", UnitPrice = 250m },
        new Product { Sku = "DEV-001", Name = "Developpement fonctionnalite", Description = "Implementation de fonctionnalite sur mesure", UnitPrice = 600m },
        new Product { Sku = "SUP-001", Name = "Support premium", Description = "Support annuel 7/7", UnitPrice = 1200m }
    ];

    public static async Task EnsureSeedDataAsync(SQLiteAsyncConnection connection)
    {
        ArgumentNullException.ThrowIfNull(connection);

        if (!await connection.Table<Client>().AnyAsync().ConfigureAwait(false))
        {
            await connection.InsertAllAsync(Clients).ConfigureAwait(false);
        }

        if (!await connection.Table<Product>().AnyAsync().ConfigureAwait(false))
        {
            await connection.InsertAllAsync(Products).ConfigureAwait(false);
        }

        if (!await connection.Table<Invoice>().AnyAsync().ConfigureAwait(false))
        {
            await CreateSampleInvoiceAsync(connection).ConfigureAwait(false);
        }
    }

    private static async Task CreateSampleInvoiceAsync(SQLiteAsyncConnection connection)
    {
        var client = await connection.Table<Client>().FirstAsync().ConfigureAwait(false);
        var invoice = new Invoice
        {
            ClientId = client.Id,
            Number = $"FAC-{DateTime.UtcNow:yyyyMMdd}-001",
            IssueDate = DateTime.Today.AddDays(-7),
            DueDate = DateTime.Today.AddDays(21),
            Status = "Envoyee",
            Notes = "Merci pour votre collaboration continue."
        };

        await connection.InsertAsync(invoice).ConfigureAwait(false);

        var products = await connection.Table<Product>().Take(2).ToListAsync().ConfigureAwait(false);
        var details = products.Select((product, index) => new InvoiceDetail
        {
            InvoiceId = invoice.Id,
            ProductId = product.Id,
            Quantity = index + 1,
            UnitPrice = product.UnitPrice,
            Discount = index == 1 ? 50m : 0m
        });

        await connection.InsertAllAsync(details).ConfigureAwait(false);
    }
}
