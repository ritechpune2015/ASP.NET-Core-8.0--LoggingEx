using Microsoft.AspNetCore.Mvc;

namespace LoggingEx.Controllers
{
    public class HomeController : Controller
    {
        ILogger<HomeController> logger;
        public HomeController(ILogger<HomeController> logger)
        {
            this.logger = logger;
        }

        public IActionResult Index()
        {
            this.logger.LogInformation("Your are in Home Controller Index Action!");
            return View();
        }
        public IActionResult About()
        {
            this.logger.LogWarning("You are in About");
            return View();
        }

        public IActionResult Contact()
        {
            this.logger.LogError("You are in Contact!");
            return View();
        }
    }
}
