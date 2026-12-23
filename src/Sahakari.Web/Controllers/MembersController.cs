using Microsoft.AspNetCore.Mvc;

namespace Sahakari.Web.Controllers;

public class MembersController : Controller
{
    private bool IsHtmxRequest =>
        Request.Headers.ContainsKey("HX-Request");


    // GET: /Members
    public IActionResult Index()
    {
        ViewData["Title"] = "Members";

        return IsHtmxRequest ? PartialView() : View();
    }

    // GET: /Members/Create
    public IActionResult Create()
    {
        ViewData["Title"] = "Register Member";

        return IsHtmxRequest ? PartialView() : View();
    }

    // GET: /Members/Details/5
    public IActionResult Details(int id)
    {
        ViewData["Title"] = "Member Details";
        ViewData["MemberId"] = id;

        return IsHtmxRequest ? PartialView() : View();
    }
}
