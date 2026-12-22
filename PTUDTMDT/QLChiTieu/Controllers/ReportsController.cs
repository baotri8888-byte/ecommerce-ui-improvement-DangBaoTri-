using Microsoft.AspNetCore.Mvc;

namespace QLChiTieu.Controllers;

public class ReportsController : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        return View();
    }
}
