using CRMConnect.Models;
using CRMConnect.Services;
using Microsoft.AspNetCore.Mvc;

namespace CRMConnect.Controllers;

public class TasksController : BaseController
{
    private readonly TaskService _taskService;
    private readonly CustomerService _customerService;
    private readonly UserService _userService;

    public TasksController(TaskService taskService, CustomerService customerService, UserService userService)
    {
        _taskService = taskService;
        _customerService = customerService;
        _userService = userService;
    }

    // GET /Tasks?status=Pending
    public IActionResult Index(string? status)
    {
        var tasks = _taskService.GetAll();
        if (!string.IsNullOrWhiteSpace(status))
            tasks = tasks.Where(t => t.Status == status).ToList();

        ViewBag.StatusFilter = status;
        return View(tasks);
    }

    public IActionResult Form(int? id)
    {
        ViewBag.Customers = _customerService.GetAll();
        ViewBag.Reps = _userService.GetSalesReps();

        if (id == null) return View(new TaskItem { Priority = "Medium", DueDate = DateTime.Today.AddDays(7) });

        var task = _taskService.GetById(id.Value);
        if (task == null) return NotFound();
        return View(task);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Form(TaskItem task)
    {
        var (success, error) = task.TaskId == 0
            ? _taskService.Create(task)
            : _taskService.Update(task);

        if (!success)
        {
            ViewBag.Error = error;
            ViewBag.Customers = _customerService.GetAll();
            ViewBag.Reps = _userService.GetSalesReps();
            return View(task);
        }

        TempData["Message"] = task.TaskId == 0 ? "Task created." : "Task updated.";
        return RedirectToAction("Index");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult CycleStatus(int id)
    {
        _taskService.CycleStatus(id);
        return RedirectToAction("Index");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Delete(int id)
    {
        _taskService.Delete(id);
        TempData["Message"] = "Task deleted.";
        return RedirectToAction("Index");
    }
}
