using Microsoft.AspNetCore.Mvc;

namespace CollegeManagementSystem.Controllers;

public class HomeController : Controller
{
    public IActionResult Index() => View();
}