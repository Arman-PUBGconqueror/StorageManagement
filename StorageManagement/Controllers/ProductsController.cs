using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StorageManagement.Data;
using StorageManagement.Models;

namespace StorageManagement.Controllers
{
    public class ProductsController(StorageContext context) : Controller
    {

        // GET: Products
        public async Task<IActionResult> Index(string? search)
        {
            var query = context.Products.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(p =>
                    EF.Functions.Like(p.Name, $"%{search}%") ||
                    EF.Functions.Like(p.Category, $"%{search}%"));
            }

            return View(await query.OrderByDescending(p => p.Id).ToListAsync());
        }

        // GET: Products/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var product = await context.Products.FirstOrDefaultAsync(p => p.Id == id);
            if (product == null) return NotFound();

            return View(product);
        }

        // GET: Products/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Products/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,Category,Quantity,MinimumQuantity,Price,ExpirationDate,Location")] Product product)
        {
            if (ModelState.IsValid)
            {
                if (product.Quantity < 0)
                {
                    ModelState.AddModelError("", "تعداد نمی‌تواند منفی باشد.");
                    return View(product);
                }

                if (product.MinimumQuantity < 0)
                {
                    ModelState.AddModelError("", "حداقل تعداد نمی‌تواند منفی باشد.");
                    return View(product);
                }

                if (product.Price < 0)
                {
                    ModelState.AddModelError("", "قیمت نمی‌تواند منفی باشد.");
                    return View(product);
                }

                if (string.IsNullOrWhiteSpace(product.Location))
                {
                    ModelState.AddModelError("", "محل نگهداری محصول باید مشخص شود.");
                    return View(product);
                }

                if (await context.Products.AnyAsync(
                    p => p.Name == product.Name &&
                    p.Category == product.Category))
                {
                    ModelState.AddModelError("", "این محصول قبلاً ثبت شده است.");
                    return View(product);
                }

                // System-controlled logic
                product.LastOutOfStockDate =
                    product.Quantity == 0 ? DateTime.UtcNow : null;

                context.Add(product);
                await context.SaveChangesAsync();

                if (product.Quantity != 0)
                {
                    StockOperation stockOperation = new StockOperation
                    {
                        ProductId = product.Id,
                        ChangeAmount = product.Quantity,
                        OperationDate = DateTime.UtcNow.AddHours(3.5),
                        Description = "محصول جدید"
                    };

                    context.Add(stockOperation);
                    await context.SaveChangesAsync();
                }

                return RedirectToAction(nameof(Index));
            }

            return View(product);
        }

        // GET: Products/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var product = await context.Products.FindAsync(id);
            if (product == null) return NotFound();

            return View(product);
        }

        // POST: Products/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Category,Quantity,MinimumQuantity,Price,ExpirationDate,Location")] Product edited)
        {
            if (id != edited.Id) return NotFound();

            if (ModelState.IsValid)
            {
                var product = await context.Products.FindAsync(id);
                if (product == null) return NotFound();

                // Validation
                if (edited.Quantity < 0) ModelState.AddModelError("", "تعداد نمی‌تواند منفی باشد.");
                if (edited.MinimumQuantity < 0) ModelState.AddModelError("", "حداقل تعداد نمی‌تواند منفی باشد.");
                if (edited.Price < 0) ModelState.AddModelError("", "قیمت نمی‌تواند منفی باشد.");
                if (string.IsNullOrWhiteSpace(edited.Location)) ModelState.AddModelError("", "محل نگهداری محصول باید مشخص شود.");

                if (!ModelState.IsValid) return View(edited);

                // Detect transition to out-of-stock
                if (product.Quantity > 0 && edited.Quantity == 0)
                {
                    product.LastOutOfStockDate = DateTime.UtcNow;
                }

                // Update fields
                product.Name = edited.Name;
                product.Category = edited.Category;
                product.Quantity = edited.Quantity;
                product.MinimumQuantity = edited.MinimumQuantity;
                product.Price = edited.Price;
                product.ExpirationDate = edited.ExpirationDate;
                product.Location = edited.Location;

                await context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(edited);
        }

        // GET: Products/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var product = await context.Products.FirstOrDefaultAsync(p => p.Id == id);
            if (product == null) return NotFound();

            return View(product);
        }

        // POST: Products/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var product = await context.Products.FindAsync(id);
            if (product != null)
            {
                if (product.Quantity != 0)
                {
                    ModelState.AddModelError("", "امکان حذف محصول با موجودی غیر صفر وجود ندارد.");
                    return View(product);
                }

                context.Products.Remove(product);
                await context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
