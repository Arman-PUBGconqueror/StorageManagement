using StorageManagement.Enums;
using StorageManagement.Models;

namespace StorageManagement.ViewModels;

public class ReportRequestVm
{
    public ReportType ReportType { get; set; }

    public string? Category { get; set; }
    public int? ProductId { get; set; }

    public List<string> Categories { get; set; } = [];
    public List<Product> Products { get; set; } = [];
}
