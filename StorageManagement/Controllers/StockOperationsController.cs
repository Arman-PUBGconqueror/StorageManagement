using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StorageManagement.Data;
using StorageManagement.Models;
using Microsoft.EntityFrameworkCore.Query;

namespace StorageManagement.Controllers
{
    public class StockOperationsController(StorageContext context) : Controller
    {

        // GET: StockOperations
        public async Task<IActionResult> Index(string? searchString)
        {
            var storageContext = context.StockOperations
                .Include(s => s.Product)
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                storageContext = storageContext.Where(s =>
                    EF.Functions.Like(s.Product.Name, $"%{searchString}%") ||
                    EF.Functions.Like(s.Product.Category, $"%{searchString}%"));
            }

            return View(await storageContext.OrderByDescending(o => o.OperationDate).ToListAsync());
        }

        // GET: StockOperations/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var stockOperation = await context.StockOperations
                .Include(s => s.Product)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (stockOperation == null)
            {
                return NotFound();
            }

            return View(stockOperation);
        }

        // GET: StockOperations/Create
        public IActionResult Create()
        {
            ViewData["ProductId"] = new SelectList(context.Products, "Id", "Name");
            return View();
        }

        // POST: StockOperations/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,ProductId,ChangeAmount,OperationDate,Description")] StockOperation stockOperation)
        {
            ModelState.Remove("Product");

            if (ModelState.IsValid)
            {
                if (stockOperation.ChangeAmount == 0)
                {
                    ModelState.AddModelError(string.Empty, "مقدار تغییر نمی‌تواند صفر باشد");
                    ViewData["ProductId"] = new SelectList(context.Products, "Id", "Name", stockOperation.ProductId);
                    return View(stockOperation);
                }

                Product? product = await context.Products.SingleOrDefaultAsync(p => p.Id == stockOperation.ProductId);

                if (product is null)
                {
                    ModelState.AddModelError(string.Empty, "محصول انتخاب شده موجود نیست");
                    ViewData["ProductId"] = new SelectList(context.Products, "Id", "Name", stockOperation.ProductId);
                    return View(stockOperation);
                }

                if (stockOperation.ChangeAmount <= 0 &&
                    product.Quantity < -1 * stockOperation.ChangeAmount)
                {
                    ModelState.AddModelError(string.Empty, "مقدار کافی موجودی برای این عملیات وجود ندارد");
                    ViewData["ProductId"] = new SelectList(context.Products, "Id", "Name", stockOperation.ProductId);
                    return View(stockOperation);
                }

                product.Quantity += stockOperation.ChangeAmount;

                if (product.Quantity == 0)
                {
                    product.LastOutOfStockDate = DateTime.Now;
                }

                context.Update(product);
                context.Add(stockOperation);
                await context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["ProductId"] = new SelectList(context.Products, "Id", "Name", stockOperation.ProductId);
            return View(stockOperation);
        }

        // GET: StockOperations/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var stockOperation = await context.StockOperations.FindAsync(id);
            if (stockOperation == null)
            {
                return NotFound();
            }
            ViewData["ProductId"] = new SelectList(context.Products, "Id", "Category", stockOperation.ProductId);
            return View(stockOperation);
        }

        // POST: StockOperations/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,ProductId,ChangeAmount,OperationDate,Description")] StockOperation stockOperation)
        {
            if (id != stockOperation.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    context.Update(stockOperation);
                    await context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!StockOperationExists(stockOperation.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["ProductId"] = new SelectList(context.Products, "Id", "Category", stockOperation.ProductId);
            return View(stockOperation);
        }

        // GET: StockOperations/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var stockOperation = await context.StockOperations
                .Include(s => s.Product)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (stockOperation == null)
            {
                return NotFound();
            }

            return View(stockOperation);
        }

        // POST: StockOperations/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var stockOperation = await context.StockOperations.FindAsync(id);
            if (stockOperation != null)
            {
                context.StockOperations.Remove(stockOperation);
            }

            await context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool StockOperationExists(int id)
        {
            return context.StockOperations.Any(e => e.Id == id);
        }
    }
}
