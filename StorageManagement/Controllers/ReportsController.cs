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

        var fileName = $"گزارش_{vm.ReportType}_{DateTime.UtcNow:yyyyMMddHHmm}.xlsx";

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
        var ws = wb.Worksheets.Add("تمام موجودی");

        ws.Cell(1, 1).Value = "نام محصول";
        ws.Cell(1, 2).Value = "دسته‌بندی";
        ws.Cell(1, 3).Value = "تعداد";
        ws.Cell(1, 4).Value = "حداقل تعداد";
        ws.Cell(1, 5).Value = "قیمت";
        ws.Cell(1, 6).Value = "تاریخ انقضا";
        ws.Cell(1, 7).Value = "محل نگهداری";
        ws.Cell(1, 8).Value = "آخرین تاریخ تمام‌شدن موجودی";

        int row = 2;
        foreach (var p in products)
        {
            ws.Cell(row, 1).Value = p.Name;
            ws.Cell(row, 2).Value = p.Category;
            ws.Cell(row, 3).Value = p.Quantity;
            ws.Cell(row, 4).Value = p.MinimumQuantity;
            ws.Cell(row, 5).Value = p.Price;
            ws.Cell(row, 6).Value = p.ExpirationDate;
            ws.Cell(row, 7).Value = p.Location;
            ws.Cell(row, 8).Value = p.LastOutOfStockDate;

            // Highlighting logic
            if (p.Quantity == 0)
            {
                ws.Row(row).Style.Fill.BackgroundColor = XLColor.Red;
            }
            else if (p.Quantity <= p.MinimumQuantity)
            {
                ws.Row(row).Style.Fill.BackgroundColor = XLColor.Yellow;
            }

            // Expired or near expiry
            if (p.ExpirationDate.HasValue)
            {
                if (p.ExpirationDate.Value < DateTime.Today)
                    ws.Row(row).Style.Fill.BackgroundColor = XLColor.LightPink;
                else if (p.ExpirationDate.Value <= DateTime.Today.AddDays(7))
                    ws.Row(row).Style.Fill.BackgroundColor = XLColor.LightYellow;
            }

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
        var ws = wb.Worksheets.Add("موجودی کم");

        ws.Cell(1, 1).Value = "نام محصول";
        ws.Cell(1, 2).Value = "دسته‌بندی";
        ws.Cell(1, 3).Value = "تعداد";
        ws.Cell(1, 4).Value = "حداقل تعداد";
        ws.Cell(1, 5).Value = "قیمت";
        ws.Cell(1, 6).Value = "تاریخ انقضا";
        ws.Cell(1, 7).Value = "محل نگهداری";

        int row = 2;
        foreach (var p in products)
        {
            ws.Cell(row, 1).Value = p.Name;
            ws.Cell(row, 2).Value = p.Category;
            ws.Cell(row, 3).Value = p.Quantity;
            ws.Cell(row, 4).Value = p.MinimumQuantity;
            ws.Cell(row, 5).Value = p.Price;
            ws.Cell(row, 6).Value = p.ExpirationDate;
            ws.Cell(row, 7).Value = p.Location;
            // Highlighting logic
            if (p.Quantity == 0)
            {
                ws.Row(row).Style.Fill.BackgroundColor = XLColor.Red;
            }
            else if (p.Quantity <= p.MinimumQuantity)
            {
                ws.Row(row).Style.Fill.BackgroundColor = XLColor.Yellow;
            }

            // Expired or near expiry
            if (p.ExpirationDate.HasValue)
            {
                if (p.ExpirationDate.Value < DateTime.Today)
                    ws.Row(row).Style.Fill.BackgroundColor = XLColor.LightPink;
                else if (p.ExpirationDate.Value <= DateTime.Today.AddDays(7))
                    ws.Row(row).Style.Fill.BackgroundColor = XLColor.LightYellow;
            }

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

        ws.Cell(1, 1).Value = "نام محصول";
        ws.Cell(1, 2).Value = "تعداد";
        ws.Cell(1, 3).Value = "حداقل تعداد";
        ws.Cell(1, 4).Value = "قیمت";
        ws.Cell(1, 5).Value = "تاریخ انقضا";
        ws.Cell(1, 6).Value = "محل نگهداری";

        int row = 2;
        foreach (var p in products)
        {
            ws.Cell(row, 1).Value = p.Name;
            ws.Cell(row, 2).Value = p.Quantity;
            ws.Cell(row, 3).Value = p.MinimumQuantity;
            ws.Cell(row, 4).Value = p.Price;
            ws.Cell(row, 5).Value = p.ExpirationDate;
            ws.Cell(row, 6).Value = p.Location;

            if (p.ExpirationDate.HasValue && p.ExpirationDate.Value <= DateTime.Today.AddDays(7))
            {
                ws.Row(row).Style.Fill.BackgroundColor = XLColor.LightPink;
            }

            // Highlighting logic
            if (p.Quantity == 0)
            {
                ws.Row(row).Style.Fill.BackgroundColor = XLColor.Red;
            }
            else if (p.Quantity <= p.MinimumQuantity)
            {
                ws.Row(row).Style.Fill.BackgroundColor = XLColor.Yellow;
            }

            // Expired or near expiry
            if (p.ExpirationDate.HasValue)
            {
                if (p.ExpirationDate.Value < DateTime.Today)
                    ws.Row(row).Style.Fill.BackgroundColor = XLColor.LightPink;
                else if (p.ExpirationDate.Value <= DateTime.Today.AddDays(7))
                    ws.Row(row).Style.Fill.BackgroundColor = XLColor.LightYellow;
            }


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
        var ws = wb.Worksheets.Add("عملیات محصول");

        ws.Cell(1, 1).Value = "تاریخ";
        ws.Cell(1, 2).Value = "نام محصول";
        ws.Cell(1, 3).Value = "تغییر تعداد";
        ws.Cell(1, 4).Value = "توضیحات";

        int row = 2;
        foreach (var o in operations)
        {
            ws.Cell(row, 1).Value = o.OperationDate;
            ws.Cell(row, 2).Value = o.Product.Name;
            ws.Cell(row, 3).Value = o.ChangeAmount;
            ws.Cell(row, 4).Value = o.Description;

            // Green for additions, red for removals
            if (o.ChangeAmount > 0)
                ws.Row(row).Style.Fill.BackgroundColor = XLColor.LightGreen;
            else if (o.ChangeAmount < 0)
                ws.Row(row).Style.Fill.BackgroundColor = XLColor.LightCoral;

            row++;
        }

        ws.Columns().AdjustToContents();

        using var stream = new MemoryStream();
        wb.SaveAs(stream);
        return stream.ToArray();
    }
}
