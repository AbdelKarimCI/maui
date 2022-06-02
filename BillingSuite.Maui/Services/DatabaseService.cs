using BillingSuite.Models;
using SQLite;
using Microsoft.Maui.Storage;
using System.IO;
using System.Threading;

namespace BillingSuite.Services;

public class DatabaseService
{
    private const string DatabaseFileName = "billingsuite.db3";
    private readonly SemaphoreSlim _initializationSemaphore = new(1, 1);
    private SQLiteAsyncConnection? _connection;

    public async Task<SQLiteAsyncConnection> GetConnectionAsync()
    {
        if (_connection != null)
        {
            return _connection;
        }

        await _initializationSemaphore.WaitAsync().ConfigureAwait(false);
        try
        {
            if (_connection == null)
            {
                var databasePath = Path.Combine(FileSystem.AppDataDirectory, DatabaseFileName);
                _connection = new SQLiteAsyncConnection(databasePath);
                await _connection.EnableWriteAheadLoggingAsync().ConfigureAwait(false);
                await _connection.CreateTableAsync<Client>().ConfigureAwait(false);
                await _connection.CreateTableAsync<Product>().ConfigureAwait(false);
                await _connection.CreateTableAsync<Invoice>().ConfigureAwait(false);
                await _connection.CreateTableAsync<InvoiceDetail>().ConfigureAwait(false);

                await SeedData.EnsureSeedDataAsync(_connection).ConfigureAwait(false);
            }
        }
        finally
        {
            _initializationSemaphore.Release();
        }

        return _connection!;
    }
}
