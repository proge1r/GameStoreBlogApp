using Microsoft.AspNetCore.Mvc;

namespace GameStore.Web.Controllers;

public class SettingsController : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        ViewBag.CurrentTheme = Request.Cookies["UserTheme"] ?? "light";
        return View();
    }

    [HttpPost]
    public IActionResult SaveTheme(string theme)
    {
        CookieOptions options = new CookieOptions { Expires = DateTime.Now.AddDays(30) };
        Response.Cookies.Append("UserTheme", theme, options);

        return RedirectToAction("Index");
    }
}