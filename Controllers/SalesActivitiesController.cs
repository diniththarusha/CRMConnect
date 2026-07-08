using CRMConnect.Models;
using CRMConnect.Services;
using Microsoft.AspNetCore.Mvc;

namespace CRMConnect.Controllers;

public class SalesActivitiesController : BaseController
{
    private readonly SalesActivityService _activityService;
    private readonly CustomerService _customerService;
    private readonly UserService _userService;

    public SalesActivitiesController(SalesActivityService activityService, CustomerService customerService, UserService userService)
    {
        _activityService = activityService;
        _customerService = customerService;
        _userService = userService;
    }

    // GET /SalesActivities?stage=Lead
    public IActionResult Index(string? stage)
    {
        var activities = _activityService.GetAll();
        if (!string.IsNullOrWhiteSpace(stage))
            activities = activities.Where(a => a.Stage == stage).ToList();

        ViewBag.StageFilter = stage;
        return View(activities);
    }

    public IActionResult Form(int? id)
    {
        ViewBag.Customers = _customerService.GetAll();
        ViewBag.Reps = _userService.GetSalesReps();

        if (id == null) return View(new SalesActivity { Stage = "Lead" });

        var activity = _activityService.GetById(id.Value);
        if (activity == null) return NotFound();
        return View(activity);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Form(SalesActivity activity)
    {
        var (success, error) = activity.ActivityId == 0
            ? _activityService.Create(activity)
            : _activityService.Update(activity);

        if (!success)
        {
            ViewBag.Error = error;
            ViewBag.Customers = _customerService.GetAll();
            ViewBag.Reps = _userService.GetSalesReps();
            return View(activity);
        }

        TempData["Message"] = activity.ActivityId == 0 ? "Sales activity logged." : "Sales activity updated.";
        return RedirectToAction("Index");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Delete(int id)
    {
        _activityService.Delete(id);
        TempData["Message"] = "Sales activity deleted.";
        return RedirectToAction("Index");
    }
}
