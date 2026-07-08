using CRMConnect.Models;
using CRMConnect.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace CRMConnect.Controllers;

public class AdminController : BaseController
{
    private readonly UserService _userService;

    public AdminController(UserService userService)
    {
        _userService = userService;
    }

    public override void OnActionExecuting(ActionExecutingContext context)
    {
        base.OnActionExecuting(context); // enforces login first
        if (context.Result != null) return; // already redirecting to login

        if (!IsAdmin)
        {
            context.Result = new ForbidResult();
        }
    }

    // GET /Admin
    public IActionResult Index() => View(_userService.GetAll());

    public IActionResult Form(int? id)
    {
        if (id == null) return View(new User { Role = "SalesRep" });

        var user = _userService.GetById(id.Value);
        if (user == null) return NotFound();
        return View(user);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Form(User user, string? password)
    {
        (bool Success, string? Error) result;

        if (user.UserId == 0)
        {
            result = _userService.Create(user.Name, user.Email, password ?? string.Empty, user.Role);
        }
        else
        {
            result = _userService.Update(user, password);
        }

        if (!result.Success)
        {
            ViewBag.Error = result.Error;
            return View(user);
        }

        TempData["Message"] = user.UserId == 0 ? "User created." : "User updated.";
        return RedirectToAction("Index");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Delete(int id)
    {
        _userService.Delete(id);
        TempData["Message"] = "User deleted.";
        return RedirectToAction("Index");
    }
}
