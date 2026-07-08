using System.ComponentModel.DataAnnotations;

namespace CRMConnect.Models;

public class TaskItem
{
    public int TaskId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int AssignedTo { get; set; }
    public string? AssignedToName { get; set; }
    public int? CustomerId { get; set; }
    public string? CustomerName { get; set; }

    [DataType(DataType.Date)]
    public DateTime DueDate { get; set; }

    public string Status { get; set; } = "Pending"; // Pending, InProgress, Done
    public string Priority { get; set; } = "Medium"; // Low, Medium, High
}
