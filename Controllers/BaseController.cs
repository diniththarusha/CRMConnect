using CRMConnect.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;

namespace CRMConnect.Controllers;

/// <summary>
/// Inherit from this for any controller that requires a logged-in user.
/// Redirects to /Account/Login if no session user is present.
/// Also populates task-notification data for the topbar bell on every page.
/// </summary>
public class BaseController : Controller
{
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        var userId = HttpContext.Session.GetInt32("UserId");
        if (userId == null)
        {
            context.Result = new RedirectToActionResult("Login", "Account", null);
            return;
        }

        ViewBag.CurrentUserName = HttpContext.Session.GetString("UserName");
        ViewBag.CurrentUserRole = HttpContext.Session.GetString("UserRole");

        // Resolved via the service locator (rather than constructor injection) so every
        // controller gets notification data without needing TaskService added to its constructor.
        var taskService = HttpContext.RequestServices.GetService<TaskService>();
        if (taskService != null)
        {
            var dueTasks = taskService.GetDueOrOverdue();
            ViewBag.NotificationTasks = dueTasks;
            ViewBag.NotificationCount = dueTasks.Count;
        }

        base.OnActionExecuting(context);
    }

    protected bool IsAdmin => HttpContext.Session.GetString("UserRole") == "Admin";
}
