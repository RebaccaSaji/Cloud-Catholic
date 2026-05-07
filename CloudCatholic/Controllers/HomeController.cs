using System.Diagnostics;
using CloudCatholic.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CloudCatholic.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        // Adding CloudCatholicContext
        private readonly CloudCatholicContext _context;

        // Updated the HomeController to include CloudCatholicContext
        public HomeController(ILogger<HomeController> logger, CloudCatholicContext context)
        {
            _logger = logger;
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        // Updated the IActionResult method for the magazines
        public async Task<IActionResult> Magazines()
        {
            var magazines = await _context.Products
                .Where(p => p.CategoryId >= 1 && p.CategoryId <= 4 && p.IsActive == true)
                .ToListAsync();
            return View(magazines);
        }

        // Updated the IActionResult method for the books
        public async Task<IActionResult> Books()
        {
            var books = await _context.Products
                .Where(p => p.CategoryId == 5 && p.IsActive == true)
                .ToListAsync();
            return View(books);
        }

        public IActionResult Account()
        {
            return View();
        }
        public IActionResult About()
        {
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
