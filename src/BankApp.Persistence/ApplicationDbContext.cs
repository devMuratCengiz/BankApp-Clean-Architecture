using BankApp.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BankApp.Persistence;

/// <summary>
/// EF Core veri bağlamı. Kredilendirme aggregate'leri burada DbSet olarak tanımlanacak.
/// </summary>
public class ApplicationDbContext : DbContext, IApplicationDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => base.SaveChangesAsync(cancellationToken);
}
