using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StorageManagement.Data;
using StorageManagement.Enums;
using StorageManagement.ViewModels;
using ClosedXML.Excel;


namespace StorageManagement.Controllers;

public class ReportsController(StorageContext context) : Controller
{
    public async Task<IActionResult> Index()
    {
        var vm = new ReportRequestVm
        {
            Categories = context.Products.Select(x => x.Category).ToList(),
            Products = await context.Products.ToListAsync()
        };

        return View(vm);
    }

    [HttpPost]
    public async Task<IActionResult> Download(ReportRequestVm vm)
    {
        byte[] file;

        switch (vm.ReportType)
        {
            case ReportType.AllInventory:
                file = await BuildAllInventoryReport();
                break;

            case ReportType.LowStock:
                file = await BuildLowStockReport();
                break;

            case ReportType.ByCategory:
                if (vm.Category is null) return BadRequest();
                file = await BuildCategoryReport(vm.Category);
                break;

            case ReportType.ProductOperations:
                if (vm.ProductId is null) return BadRequest();
                file = await BuildProductOperationsReport(vm.ProductId.Value);
                break;

            default:
                return BadRequest();
        }

        var fileName = $"{vm.ReportType}_{DateTime.UtcNow:yyyyMMddHHmm}.xlsx";

        return File(
            file,
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            fileName
        );
    }

    private async Task<byte[]> BuildAllInventoryReport()
    {
        var products = await context.Products.ToListAsync();

        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add("All Inventory");

        ws.Cell(1, 1).Value = "Name";
        ws.Cell(1, 2).Value = "Category";
        ws.Cell(1, 3).Value = "Quantity";
        ws.Cell(1, 4).Value = "Minimum Quantity";
        ws.Cell(1, 5).Value = "Last Out Of Stock";

        int row = 2;
        foreach (var p in products)
        {
            ws.Cell(row, 1).Value = p.Name;
            ws.Cell(row, 2).Value = p.Category;
            ws.Cell(row, 3).Value = p.Quantity;
            ws.Cell(row, 4).Value = p.MinimumQuantity;
            ws.Cell(row, 5).Value = p.LastOutOfStockDate;
            row++;
        }

        ws.Columns().AdjustToContents();

        using var stream = new MemoryStream();
        wb.SaveAs(stream);
        return stream.ToArray();
    }

    private async Task<byte[]> BuildLowStockReport()
    {
        var products = await context.Products
            .Where(p => p.Quantity <= p.MinimumQuantity)
            .ToListAsync();

        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add("Low Stock");

        ws.Cell(1, 1).Value = "Name";
        ws.Cell(1, 2).Value = "Category";
        ws.Cell(1, 3).Value = "Quantity";
        ws.Cell(1, 4).Value = "Minimum Quantity";

        int row = 2;
        foreach (var p in products)
        {
            ws.Cell(row, 1).Value = p.Name;
            ws.Cell(row, 2).Value = p.Category;
            ws.Cell(row, 3).Value = p.Quantity;
            ws.Cell(row, 4).Value = p.MinimumQuantity;
            row++;
        }

        ws.Columns().AdjustToContents();

        using var stream = new MemoryStream();
        wb.SaveAs(stream);
        return stream.ToArray();
    }

    private async Task<byte[]> BuildCategoryReport(string category)
    {
        var products = await context.Products
            .Where(p => p.Category == category)
            .ToListAsync();

        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add(category);

        ws.Cell(1, 1).Value = "Name";
        ws.Cell(1, 2).Value = "Quantity";
        ws.Cell(1, 3).Value = "Minimum Quantity";

        int row = 2;
        foreach (var p in products)
        {
            ws.Cell(row, 1).Value = p.Name;
            ws.Cell(row, 2).Value = p.Quantity;
            ws.Cell(row, 3).Value = p.MinimumQuantity;
            row++;
        }

        ws.Columns().AdjustToContents();

        using var stream = new MemoryStream();
        wb.SaveAs(stream);
        return stream.ToArray();
    }

    private async Task<byte[]> BuildProductOperationsReport(int productId)
    {
        var operations = await context.StockOperations
            .Include(o => o.Product)
            .Where(o => o.ProductId == productId)
            .OrderBy(o => o.OperationDate)
            .ToListAsync();

        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add("Operations");

        ws.Cell(1, 1).Value = "Date";
        ws.Cell(1, 2).Value = "Product";
        ws.Cell(1, 3).Value = "Change Amount";
        ws.Cell(1, 4).Value = "Description";

        int row = 2;
        foreach (var o in operations)
        {
            ws.Cell(row, 1).Value = o.OperationDate;
            ws.Cell(row, 2).Value = o.Product.Name;
            ws.Cell(row, 3).Value = o.ChangeAmount;
            ws.Cell(row, 4).Value = o.Description;
            row++;
        }

        ws.Columns().AdjustToContents();

        using var stream = new MemoryStream();
        wb.SaveAs(stream);
        return stream.ToArray();
    }


}
