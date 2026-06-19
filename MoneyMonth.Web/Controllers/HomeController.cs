using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MoneyMonth.Application.Services;
using MoneyMonth.Domain.Entities;

namespace MoneyMonth.Web.Controllers;

[Authorize]
public class HomeController : Controller
{
    private readonly IDashboardService _dashboardService;
    private readonly UserManager<ApplicationUser> _userManager;

    public HomeController(IDashboardService dashboardService, UserManager<ApplicationUser> userManager)
    {
        _dashboardService = dashboardService;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var userId = _userManager.GetUserId(User);
        if (userId == null) return Challenge();

        var now = DateTime.UtcNow;
        var startDate = new DateTime(now.Year, now.Month, 1).ToUniversalTime();
        var endDate = startDate.AddMonths(1).AddDays(-1).ToUniversalTime();

        var dashboardData = await _dashboardService.GetDashboardDataAsync(userId, startDate, endDate);

        return View(dashboardData);
    }

    public IActionResult Privacy()
    {
        return View();
    }
}
