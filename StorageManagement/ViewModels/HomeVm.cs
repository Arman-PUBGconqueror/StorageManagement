using StorageManagement.Models;

namespace StorageManagement.ViewModels;

public class HomeVm
{
    public List<Product> LowStockProducts { get; set; } = [];
    public ReportRequestVm ReportRequestVm { get; set; }
    public int TotalProducts { get; set; }
}
