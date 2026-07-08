namespace CRMConnect.Models;

public class CommunicationLog
{
    public int LogId { get; set; }
    public int CustomerId { get; set; }
    public string? CustomerName { get; set; }
    public int RepId { get; set; }
    public string? RepName { get; set; }
    public string LogType { get; set; } = "Call"; // Call, Email, Meeting
    public string Summary { get; set; } = string.Empty;
    public DateTime LogDate { get; set; }
}
