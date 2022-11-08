using BillingSuite.Domain.SampleData;
using BillingSuite.Models;
using SQLite;
using System.Linq;

namespace BillingSuite.Services;

public static class SeedData
{
    public static async Task EnsureSeedDataAsync(SQLiteAsyncConnection connection)
    {
        ArgumentNullException.ThrowIfNull(connection);

        await SeedClientsAsync(connection).ConfigureAwait(false);
        await SeedProductsAsync(connection).ConfigureAwait(false);

        if (!await connection.Table<Invoice>().AnyAsync().ConfigureAwait(false))
        {
            await CreateSampleInvoiceAsync(connection).ConfigureAwait(false);
        }
    }

    private static async Task SeedClientsAsync(SQLiteAsyncConnection connection)
    {
        if (await connection.Table<Client>().AnyAsync().ConfigureAwait(false))
        {
            return;
        }

        await connection.InsertAllAsync(BillingSeed.Clients.ToArray()).ConfigureAwait(false);
    }

    private static async Task SeedProductsAsync(SQLiteAsyncConnection connection)
    {
        if (await connection.Table<Product>().AnyAsync().ConfigureAwait(false))
        {
            return;
        }

        await connection.InsertAllAsync(BillingSeed.Products.ToArray()).ConfigureAwait(false);
    }

    private static async Task CreateSampleInvoiceAsync(SQLiteAsyncConnection connection)
    {
        var client = await connection.Table<Client>().FirstAsync().ConfigureAwait(false);
        var invoice = BillingSeed.BuildSampleInvoice();
        invoice.ClientId = client.Id;

        await connection.InsertAsync(invoice).ConfigureAwait(false);

        var products = await connection.Table<Product>().Take(2).ToListAsync().ConfigureAwait(false);
        if (products.Count < 2)
        {
            return;
        }

        var details = BillingSeed.BuildInvoiceDetails(invoice, products).ToArray();
        await connection.InsertAllAsync(details).ConfigureAwait(false);
    }
}
