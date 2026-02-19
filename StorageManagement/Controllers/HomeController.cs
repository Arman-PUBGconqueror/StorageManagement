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
                .Where(p => p.Quantity <= p.MinimumQuantity ||
                            (p.ExpirationDate.HasValue && p.ExpirationDate.Value <= DateTime.Today.AddDays(7)))
                .ToListAsync();

            // Create a single string message for the ticker
            ViewBag.LowStockTicker = string.Join(" | ",
                lowStockProducts.Select(p =>
                {
                    if (p.Quantity == 0)
                        return $"{p.Name} تمام شده است!";
                    else if (p.Quantity <= p.MinimumQuantity)
                        return $"{p.Name} موجودی کم دارد ({p.Quantity})";
                    else if (p.ExpirationDate.HasValue)
                    {
                        if (p.ExpirationDate.Value < DateTime.Today)
                            return $"{p.Name} منقضی شده ({p.ExpirationDate:yyyy/MM/dd})";
                        else if (p.ExpirationDate.Value <= DateTime.Today.AddDays(7))
                            return $"{p.Name} تاریخ انقضا نزدیک دارد ({p.ExpirationDate:yyyy/MM/dd})";
                    }
                    return ""; // fallback
                }).Where(msg => !string.IsNullOrEmpty(msg))
            );


            ReportRequestVm reportRequestVm = new ReportRequestVm
            {
                Categories = await context.Products.Select(p => p.Category).Distinct().ToListAsync(),
                Products = await context.Products.ToListAsync()
            };

            int totalProducts = await context.Products.CountAsync();

            int lowStockProductsCount = await context.Products.Where(p => p.Quantity < p.MinimumQuantity).CountAsync();

            int expiredCount = await context.Products
                .CountAsync(p => p.ExpirationDate.HasValue &&
                                 p.ExpirationDate.Value < DateTime.Today);

            int expiringSoonCount = await context.Products
                .CountAsync(p => p.ExpirationDate.HasValue &&
                                 p.ExpirationDate.Value >= DateTime.Today &&
                                 p.ExpirationDate.Value <= DateTime.Today.AddDays(7));

            return View(new HomeVm
            {
                LowStockProducts = lowStockProducts,
                ReportRequestVm = reportRequestVm,
                TotalProducts = totalProducts,
                ExpiredProductsCount = expiredCount,
                ExpiringSoonProductsCount = expiringSoonCount,
                LowStockProductsCount = lowStockProductsCount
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

        public IActionResult DownloadManual()
        {
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "files", "راهنمای_سیستم_مدیریت_انبار.pdf");

            if (!System.IO.File.Exists(filePath))
            {
                TempData["ManualError"] = "فایل راهنما در حال حاضر موجود نیست.";
                return RedirectToAction("Index");
            }

            var fileBytes = System.IO.File.ReadAllBytes(filePath);
            return File(fileBytes, "application/pdf", "راهنمای_سیستم_مدیریت_انبار.pdf");
        }
    }
}
