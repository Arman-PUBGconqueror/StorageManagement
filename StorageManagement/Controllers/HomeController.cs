using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StorageManagement.Data;
using StorageManagement.Models;
using StorageManagement.ViewModels;
using System.Diagnostics;

namespace StorageManagement.Controllers
{
    public class HomeController(ILogger<HomeController> logger, StorageContext context) : Controller
    {
        public async Task<IActionResult> Index()
        {
            var lowStockProducts = await context.Products
                .Where(p => p.Quantity <= p.MinimumQuantity)
                .ToListAsync();

            // Create a single string message for the ticker
            ViewBag.LowStockTicker = string.Join(" | ",
                lowStockProducts.Select(p => p.Quantity == 0
                    ? $"{p.Name} is OUT OF STOCK!"
                    : $"{p.Name} is low on stock ({p.Quantity})"));

            ReportRequestVm reportRequestVm = new ReportRequestVm
            {
                Categories = await context.Products.Select(p => p.Category).Distinct().ToListAsync(),
                Products = await context.Products.ToListAsync()
            };

            int totalProducts = await context.Products.CountAsync();

            return View(new HomeVm
            {
                LowStockProducts = lowStockProducts,
                ReportRequestVm = reportRequestVm,
                TotalProducts = totalProducts
            });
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
