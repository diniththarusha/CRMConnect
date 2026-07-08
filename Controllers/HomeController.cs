using CRMConnect.Services;
using Microsoft.AspNetCore.Mvc;

namespace CRMConnect.Controllers;

public class HomeController : BaseController
{
    private readonly CustomerService _customerService;
    private readonly TaskService _taskService;
    private readonly SalesActivityService _activityService;

    public HomeController(CustomerService customerService, TaskService taskService, SalesActivityService activityService)
    {
        _customerService = customerService;
        _taskService = taskService;
        _activityService = activityService;
    }

    public IActionResult Index()
    {
        var tasks = _taskService.GetAll();
        var activities = _activityService.GetAll();

        ViewBag.CustomerCount = _customerService.GetAll().Count;
        ViewBag.OpenTaskCount = tasks.Count(t => t.Status != "Done");
        ViewBag.ActiveDealCount = activities.Count(a => a.Stage != "Closed");
        ViewBag.RecentActivities = activities.Take(5).ToList();
        ViewBag.UpcomingTasks = tasks.Where(t => t.Status != "Done").OrderBy(t => t.DueDate).Take(5).ToList();

        return View();
    }

    public IActionResult Error() => View();
}
