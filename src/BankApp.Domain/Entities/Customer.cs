using BankApp.Core.Repositories;

namespace BankApp.Domain.Entities;

/// <summary>
/// Tüm müşteri tipleri için ortak taban sınıf (bireysel ve kurumsal).
/// </summary>
public abstract class Customer : Entity<Guid>
{
    /// <summary>
    /// Banka tarafından atanan benzersiz müşteri numarası.
    /// </summary>
    public string CustomerNumber { get; set; } = string.Empty;

    /// <summary>
    /// Müşteri tipi: Bireysel veya Kurumsal.
    /// </summary>
    public CustomerType CustomerType { get; protected set; }

    /// <summary>
    /// İletişim e-posta adresi.
    /// </summary>
    public string? Email { get; set; }

    /// <summary>
    /// İletişim telefon numarası.
    /// </summary>
    public string? PhoneNumber { get; set; }

    /// <summary>
    /// Adres (açık adres metni).
    /// </summary>
    public string? Address { get; set; }

    /// <summary>
    /// Aktif / pasif durumu.
    /// </summary>
    public bool IsActive { get; set; } = true;
}
