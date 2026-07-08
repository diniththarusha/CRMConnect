using CRMConnect.Data;
using CRMConnect.Models;

namespace CRMConnect.Services;

public class TaskService
{
    private readonly TaskRepository _repository;
    private static readonly string[] ValidStatuses = { "Pending", "InProgress", "Done" };
    private static readonly string[] ValidPriorities = { "Low", "Medium", "High" };

    public TaskService(TaskRepository repository)
    {
        _repository = repository;
    }

    public List<TaskItem> GetAll() => _repository.GetAll();
    public TaskItem? GetById(int id) => _repository.GetById(id);

    /// <summary>Tasks not yet Done, with a due date today or in the past — used for the notification bell.</summary>
    public List<TaskItem> GetDueOrOverdue() =>
        _repository.GetAll()
            .Where(t => t.Status != "Done" && t.DueDate.Date <= DateTime.Today)
            .OrderBy(t => t.DueDate)
            .ToList();

    public (bool Success, string? Error) Create(TaskItem task)
    {
        var error = Validate(task);
        if (error != null) return (false, error);
        task.Status = "Pending";
        _repository.Insert(task);
        return (true, null);
    }

    public (bool Success, string? Error) Update(TaskItem task)
    {
        var error = Validate(task);
        if (error != null) return (false, error);
        if (_repository.GetById(task.TaskId) == null) return (false, "Task not found.");
        _repository.Update(task);
        return (true, null);
    }

    /// <summary>Cycles a task through Pending -> InProgress -> Done -> Pending.</summary>
    public void CycleStatus(int id)
    {
        var task = _repository.GetById(id);
        if (task == null) return;
        var nextIndex = (Array.IndexOf(ValidStatuses, task.Status) + 1) % ValidStatuses.Length;
        _repository.UpdateStatus(id, ValidStatuses[nextIndex]);
    }

    public void Delete(int id) => _repository.Delete(id);

    private static string? Validate(TaskItem task)
    {
        if (string.IsNullOrWhiteSpace(task.Title)) return "Task title is required.";
        if (task.AssignedTo <= 0) return "Please assign this task to a rep.";
        if (!ValidPriorities.Contains(task.Priority)) return "Invalid priority selected.";
        return null;
    }
}
