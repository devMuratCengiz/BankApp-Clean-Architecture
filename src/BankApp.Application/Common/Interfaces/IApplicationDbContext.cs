namespace BankApp.Application.Common.Interfaces;

/// <summary>
/// Uygulama veri bağlamı arayüzü. Persistence katmanında implemente edilir (Clean Architecture).
/// </summary>
public interface IApplicationDbContext
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
