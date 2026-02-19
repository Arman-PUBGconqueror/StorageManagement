using StorageManagement.Models;

namespace StorageManagement.ViewModels;

public class HomeVm
{
    public List<Product> LowStockProducts { get; set; } = [];
    public ReportRequestVm ReportRequestVm { get; set; }

    public int TotalProducts { get; set; }

    public int ExpiredProductsCount { get; set; }
    public int ExpiringSoonProductsCount { get; set; }
    public int LowStockProductsCount { get; set; }
}
