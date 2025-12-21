using StorageManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace StorageManagement.Data;

public class StorageContext : DbContext
{
    public StorageContext(DbContextOptions<StorageContext> options)
        : base(options)
    {
    }

    public DbSet<Product> Products { get; set; }
    public DbSet<StockOperation> StockOperations { get; set; }
}