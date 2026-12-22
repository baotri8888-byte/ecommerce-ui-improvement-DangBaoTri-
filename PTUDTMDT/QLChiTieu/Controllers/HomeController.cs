using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using QLChiTieu.Models;
using QLChiTieu.Services;

namespace QLChiTieu.Controllers;

public class HomeController(IDashboardService dashboardService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(int? year, int? month, CancellationToken cancellationToken)
    {
        var viewModel = await dashboardService.GetDashboardAsync(year, month, cancellationToken);
        return View(viewModel);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
