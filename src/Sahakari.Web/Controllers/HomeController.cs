using System.Diagnostics;

using Microsoft.AspNetCore.Mvc;

using Sahakari.Web.Models;

namespace Sahakari.Web.Controllers;

public class HomeController : Controller
{
    private bool IsHtmxRequest =>
        Request.Headers.ContainsKey("HX-Request");

    public IActionResult Index()
    {
        ViewData["Title"] = "Home Page";

        return IsHtmxRequest ? PartialView() : View();
    }

    public IActionResult Privacy()
    {
        ViewData["Title"] = "Privacy Policy";

        return IsHtmxRequest ? PartialView() : View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}