using System.Linq.Expressions;
using BankApp.Core.Common;

namespace BankApp.Core.Repositories;

/// <summary>
/// Tüm entity'ler için generic async repository arayüzü. Entity Framework Core ile implemente edilir.
/// </summary>
/// <typeparam name="TEntity">Entity tipi (Entity&lt;TId&gt; türevi).</typeparam>
/// <typeparam name="TId">Birincil anahtar tipi.</typeparam>
public interface IRepository<TEntity, TId> where TEntity : Entity<TId> where TId : notnull
{
    /// <summary>
    /// Belirtilen id ile tek kayıt getirir.
    /// </summary>
    Task<TEntity?> GetAsync(TId id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Sayfalama destekli liste getirir. İsteğe bağlı filtre uygulanabilir.
    /// </summary>
    /// <param name="predicate">Filtre (null ise tüm kayıtlar).</param>
    /// <param name="page">Sayfa numarası (1 tabanlı).</param>
    /// <param name="pageSize">Sayfa boyutu.</param>
    Task<PagedResult<TEntity>> GetListAsync(
        Expression<Func<TEntity, bool>>? predicate = null,
        int page = 1,
        int pageSize = 10,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Belirtilen koşula uyan kayıt var mı kontrol eder.
    /// </summary>
    /// <param name="predicate">Filtre (null ise herhangi bir kayıt var mı).</param>
    Task<bool> AnyAsync(
        Expression<Func<TEntity, bool>>? predicate = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Tek kayıt ekler.
    /// </summary>
    Task AddAsync(TEntity entity, CancellationToken cancellationToken = default);

    /// <summary>
    /// Toplu kayıt ekler.
    /// </summary>
    Task AddRangeAsync(IEnumerable<TEntity> entities, CancellationToken cancellationToken = default);

    /// <summary>
    /// Tek kayıt günceller.
    /// </summary>
    Task UpdateAsync(TEntity entity, CancellationToken cancellationToken = default);

    /// <summary>
    /// Toplu kayıt günceller.
    /// </summary>
    Task UpdateRangeAsync(IEnumerable<TEntity> entities, CancellationToken cancellationToken = default);

    /// <summary>
    /// Tek kayıt siler.
    /// </summary>
    Task DeleteAsync(TEntity entity, CancellationToken cancellationToken = default);

    /// <summary>
    /// Toplu kayıt siler.
    /// </summary>
    Task DeleteRangeAsync(IEnumerable<TEntity> entities, CancellationToken cancellationToken = default);
}
