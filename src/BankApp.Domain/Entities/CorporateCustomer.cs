namespace BankApp.Domain.Entities;

/// <summary>
/// Corporate (legal entity) customer.
/// </summary>
public class CorporateCustomer : Customer
{
    public CorporateCustomer()
    {
        CustomerType = CustomerType.Corporate;
    }

    /// <summary>
    /// Company legal name / trade title.
    /// </summary>
    public string CompanyName { get; set; } = string.Empty;

    /// <summary>
    /// Tax number (10 digits).
    /// </summary>
    public string TaxNumber { get; set; } = string.Empty;

    /// <summary>
    /// Tax office name.
    /// </summary>
    public string? TaxOffice { get; set; }

    /// <summary>
    /// Trade registry number.
    /// </summary>
    public string? TradeRegistryNumber { get; set; }

    /// <summary>
    /// Authorized person full name.
    /// </summary>
    public string AuthorizedPersonName { get; set; } = string.Empty;

    /// <summary>
    /// Authorized person identity number.
    /// </summary>
    public string? AuthorizedPersonIdentityNumber { get; set; }

    /// <summary>
    /// Authorized person title (e.g. CEO, CFO).
    /// </summary>
    public string? AuthorizedPersonTitle { get; set; }

    /// <summary>
    /// Company sector / industry (e.g. Manufacturing, Trade, Services).
    /// </summary>
    public string? Sector { get; set; }

    /// <summary>
    /// Annual revenue (for credit assessment).
    /// </summary>
    public decimal? AnnualRevenue { get; set; }
}
