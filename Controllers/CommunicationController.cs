using CRMConnect.Models;
using CRMConnect.Services;
using Microsoft.AspNetCore.Mvc;

namespace CRMConnect.Controllers;

public class CommunicationController : BaseController
{
    private readonly CommunicationLogService _logService;
    private readonly CustomerService _customerService;
    private readonly UserService _userService;

    public CommunicationController(CommunicationLogService logService, CustomerService customerService, UserService userService)
    {
        _logService = logService;
        _customerService = customerService;
        _userService = userService;
    }

    // GET /Communication
    public IActionResult Index()
    {
        return View(_logService.GetAll());
    }

    public IActionResult Form(int? customerId)
    {
        ViewBag.Customers = _customerService.GetAll();
        ViewBag.Reps = _userService.GetSalesReps();
        return View(new CommunicationLog { CustomerId = customerId ?? 0, LogType = "Call" });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Form(CommunicationLog log)
    {
        var (success, error) = _logService.Create(log);
        if (!success)
        {
            ViewBag.Error = error;
            ViewBag.Customers = _customerService.GetAll();
            ViewBag.Reps = _userService.GetSalesReps();
            return View(log);
        }

        TempData["Message"] = "Communication logged.";
        return RedirectToAction("Details", "Customers", new { id = log.CustomerId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Delete(int id, int customerId)
    {
        _logService.Delete(id);
        TempData["Message"] = "Log entry deleted.";
        return RedirectToAction("Details", "Customers", new { id = customerId });
    }
}
