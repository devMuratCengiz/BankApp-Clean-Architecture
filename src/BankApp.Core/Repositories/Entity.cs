namespace BankApp.Core.Repositories;

/// <summary>
/// Veritabanı varlıkları için temel sınıf. Domain/Entities içindeki tüm varlıklar bu sınıftan türetilir.
/// </summary>
/// <typeparam name="TId">Birincil anahtar tipi (örn. Guid, int, long).</typeparam>
public abstract class Entity<TId> where TId : notnull
{
    /// <summary>
    /// Birincil anahtar. Varsayılan değer: value type için 0, Guid için Guid.Empty.
    /// </summary>
    public TId Id { get; protected set; } = default!;

    public DateTime? CreatedDate { get; set; }
    public DateTime? UpdatedDate { get; set; }
    public DateTime? DeletedDate { get; set; }

    protected Entity(): base()
    {
        CreatedDate = DateTime.UtcNow;
    }
}
