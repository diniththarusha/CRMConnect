using CRMConnect.Models;
using CRMConnect.Services;
using Microsoft.AspNetCore.Mvc;

namespace CRMConnect.Controllers;

public class CustomersController : BaseController
{
    private readonly CustomerService _customerService;
    private readonly UserService _userService;
    private readonly SalesActivityService _activityService;
    private readonly CommunicationLogService _logService;

    public CustomersController(
        CustomerService customerService,
        UserService userService,
        SalesActivityService activityService,
        CommunicationLogService logService)
    {
        _customerService = customerService;
        _userService = userService;
        _activityService = activityService;
        _logService = logService;
    }

    // GET /Customers
    public IActionResult Index(string? search)
    {
        var customers = _customerService.GetAll();
        if (!string.IsNullOrWhiteSpace(search))
        {
            customers = customers
                .Where(c => c.Name.Contains(search, StringComparison.OrdinalIgnoreCase)
                         || (c.Company?.Contains(search, StringComparison.OrdinalIgnoreCase) ?? false))
                .ToList();
        }
        ViewBag.Search = search;
        return View(customers);
    }

    // GET /Customers/Details/5
    public IActionResult Details(int id)
    {
        var customer = _customerService.GetById(id);
        if (customer == null) return NotFound();

        ViewBag.Activities = _activityService.GetByCustomerId(id);
        ViewBag.Logs = _logService.GetByCustomerId(id);
        return View(customer);
    }

    // GET /Customers/Form  (Add)
    // GET /Customers/Form/5  (Edit)
    public IActionResult Form(int? id)
    {
        ViewBag.Reps = _userService.GetSalesReps();

        if (id == null) return View(new Customer());

        var customer = _customerService.GetById(id.Value);
        if (customer == null) return NotFound();
        return View(customer);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Form(Customer customer)
    {
        var (success, error) = customer.CustomerId == 0
            ? _customerService.Create(customer)
            : _customerService.Update(customer);

        if (!success)
        {
            ViewBag.Error = error;
            ViewBag.Reps = _userService.GetSalesReps();
            return View(customer);
        }

        TempData["Message"] = customer.CustomerId == 0 ? "Customer added." : "Customer updated.";
        return RedirectToAction("Index");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Delete(int id)
    {
        _customerService.Delete(id);
        TempData["Message"] = "Customer deleted.";
        return RedirectToAction("Index");
    }
}
