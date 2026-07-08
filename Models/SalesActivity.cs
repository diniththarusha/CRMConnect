namespace CRMConnect.Models;

public class SalesActivity
{
    public int ActivityId { get; set; }
    public int CustomerId { get; set; }
    public string? CustomerName { get; set; } // populated via join for display
    public int RepId { get; set; }
    public string? RepName { get; set; }
    public string Stage { get; set; } = "Lead"; // Lead, Negotiation, Closed
    public decimal? ActivityValue { get; set; }
    public DateTime ActivityDate { get; set; }
    public string? Notes { get; set; }
}
