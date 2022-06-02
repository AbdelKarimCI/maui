using BillingSuite.Services;
using SQLite;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

namespace BillingSuite.Repositories;

public abstract class RepositoryBase<TEntity> where TEntity : class, new()
{
    private readonly DatabaseService _databaseService;

    protected RepositoryBase(DatabaseService databaseService)
    {
        _databaseService = databaseService;
    }

    protected async Task<SQLiteAsyncConnection> GetConnectionAsync() => await _databaseService.GetConnectionAsync().ConfigureAwait(false);

    public virtual async Task<IReadOnlyList<TEntity>> GetAllAsync(
        Expression<Func<TEntity, bool>>? predicate = null,
        Func<IEnumerable<TEntity>, IEnumerable<TEntity>>? orderBy = null)
    {
        var connection = await GetConnectionAsync().ConfigureAwait(false);
        var query = connection.Table<TEntity>();
        if (predicate != null)
        {
            query = query.Where(predicate);
        }

        var results = await query.ToListAsync().ConfigureAwait(false);
        return orderBy != null ? orderBy(results).ToList() : results;
    }

    public virtual async Task<TEntity?> GetByIdAsync(int id)
    {
        var connection = await GetConnectionAsync().ConfigureAwait(false);
        return await connection.FindAsync<TEntity>(id).ConfigureAwait(false);
    }

    public virtual async Task<int> InsertAsync(TEntity entity)
    {
        var connection = await GetConnectionAsync().ConfigureAwait(false);
        return await connection.InsertAsync(entity).ConfigureAwait(false);
    }

    public virtual async Task<int> UpdateAsync(TEntity entity)
    {
        var connection = await GetConnectionAsync().ConfigureAwait(false);
        return await connection.UpdateAsync(entity).ConfigureAwait(false);
    }

    public virtual async Task<int> DeleteAsync(TEntity entity)
    {
        var connection = await GetConnectionAsync().ConfigureAwait(false);
        return await connection.DeleteAsync(entity).ConfigureAwait(false);
    }
}
