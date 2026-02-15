namespace BankApp.Domain.Entities;

/// <summary>
/// Individual (natural person) customer.
/// </summary>
public class IndividualCustomer : Customer
{
    public IndividualCustomer()
    {
        CustomerType = CustomerType.Individual;
    }

    /// <summary>
    /// National identity number (11 digits, e.g. Turkish ID).
    /// </summary>
    public string IdentityNumber { get; set; } = string.Empty;

    /// <summary>
    /// First name.
    /// </summary>
    public string FirstName { get; set; } = string.Empty;

    /// <summary>
    /// Last name.
    /// </summary>
    public string LastName { get; set; } = string.Empty;

    /// <summary>
    /// Date of birth.
    /// </summary>
    public DateTime? BirthDate { get; set; }

    /// <summary>
    /// Gender (e.g. M Male, F Female).
    /// </summary>
    public string? Gender { get; set; }

    /// <summary>
    /// Nationality.
    /// </summary>
    public string? Nationality { get; set; }

    /// <summary>
    /// Occupation / job title.
    /// </summary>
    public string? Occupation { get; set; }

    /// <summary>
    /// Monthly income (for credit assessment).
    /// </summary>
    public decimal? MonthlyIncome { get; set; }
}
