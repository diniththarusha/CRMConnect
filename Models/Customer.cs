namespace CRMConnect.Models;

public class Customer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? Company { get; set; }
    public string? Address { get; set; }
    public int? AssignedRepId { get; set; }
    public string? AssignedRepName { get; set; } // populated via join for display
    public DateTime CreatedDate { get; set; }
}
