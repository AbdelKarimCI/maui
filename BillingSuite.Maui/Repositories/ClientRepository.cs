using BillingSuite.Models;
using BillingSuite.Services;
using System.Linq;

namespace BillingSuite.Repositories;

public class ClientRepository : RepositoryBase<Client>
{
    public ClientRepository(DatabaseService databaseService) : base(databaseService)
    {
    }

    public Task<IReadOnlyList<Client>> SearchAsync(string searchTerm)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
        {
            return GetAllAsync(orderBy: clients => clients.OrderBy(client => client.FullName));
        }

        searchTerm = searchTerm.Trim();
        return GetAllAsync(client => client.FullName.Contains(searchTerm) || client.Email.Contains(searchTerm),
            clients => clients.OrderBy(client => client.FullName));
    }
}
