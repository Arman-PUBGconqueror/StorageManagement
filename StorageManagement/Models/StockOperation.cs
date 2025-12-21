namespace StorageManagement.Models;

public class StockOperation
{
    public int Id { get; set; }

    public int ProductId { get; set; }
    public Product Product { get; set; }

    public int ChangeAmount { get; set; }

    public DateTime OperationDate { get; set; }

    public string? Description { get; set; }
}