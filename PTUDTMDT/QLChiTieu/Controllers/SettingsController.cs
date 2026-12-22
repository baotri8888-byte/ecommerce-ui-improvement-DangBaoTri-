using Microsoft.AspNetCore.Mvc;

namespace QLChiTieu.Controllers;

public class SettingsController : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        return View();
    }
}
