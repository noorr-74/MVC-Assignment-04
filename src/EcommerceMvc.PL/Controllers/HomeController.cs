using System.Diagnostics;
using EcommerceMvc.PL.Models;
using Microsoft.AspNetCore.Mvc;

namespace EcommerceMvc.PL.Controllers;

public class HomeController(IConfiguration config) : Controller
{
    public IActionResult Index() => View();

    /// <summary>Shown for unhandled exceptions (the exception handler re-executes this action).</summary>
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        Response.StatusCode = StatusCodes.Status500InternalServerError;
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    /// <summary>Shown for 404/403/... responses without a body (see UseStatusCodePagesWithReExecute).</summary>
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult StatusCode(int code)
    {
        Response.StatusCode = code;
        return code == StatusCodes.Status404NotFound
            ? View("NotFound")
            : View("Error", new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    /// <summary>Lets you check the error page. Disabled unless Diagnostics:CrashEndpoint is true.</summary>
    public IActionResult Crash()
    {
        if (!config.GetValue<bool>("Diagnostics:CrashEndpoint")) return NotFound();
        throw new InvalidOperationException("Demo failure");
    }
}
