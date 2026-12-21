using Microsoft.AspNetCore.Mvc;
using SchoolLibrary.Services;

namespace SchoolLibrary.Web.Controllers;

public class HomeController(DashboardService dashboard) : AppController
{
    [HttpGet]
    public IActionResult Index() => View(dashboard.GetStats(DateTime.Today));
}
