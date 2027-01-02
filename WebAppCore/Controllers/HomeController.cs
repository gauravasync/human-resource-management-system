using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using WebAppCore.Data;
using WebAppCore.Models;

namespace WebAppCore.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly DataAccessLayer _dataAccess;

        public HomeController(ILogger<HomeController> logger, DataAccessLayer dal)
        {
            _logger = logger;
            _dataAccess = dal;
        }

        public IActionResult Index()
        {
            var thought = _dataAccess.GetThoughtOfTheDay();
            ViewBag.Thought = thought;
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
