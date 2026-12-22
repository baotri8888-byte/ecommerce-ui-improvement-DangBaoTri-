using Microsoft.AspNetCore.Mvc;

namespace QLChiTieu.Controllers;

public class BudgetsController : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        return View();
    }
}
