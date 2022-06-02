using BillingSuite.Models;
using BillingSuite.Services;
using System.Linq;

namespace BillingSuite.Repositories;

public class ProductRepository : RepositoryBase<Product>
{
    public ProductRepository(DatabaseService databaseService) : base(databaseService)
    {
    }

    public Task<IReadOnlyList<Product>> SearchAsync(string searchTerm)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
        {
            return GetAllAsync(orderBy: products => products.OrderBy(product => product.Name));
        }

        searchTerm = searchTerm.Trim();
        return GetAllAsync(product => product.Name.Contains(searchTerm) || product.Sku.Contains(searchTerm),
            products => products.OrderBy(product => product.Name));
    }
}
