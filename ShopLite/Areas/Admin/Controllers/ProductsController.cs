using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShopLite.Data;
using ShopLite.Models;

namespace ShopLite.Areas.Admin.Controllers;
[Area("Admin")]
[Authorize(Roles = "Admin")]
public class ProductsController : Controller
{
    private readonly AppDbContext _db;
    public ProductsController(AppDbContext db) { _db = db; }

    // LIST
    public async Task<IActionResult> Index(string? q, int? categoryId)
    {
        var query = _db.Products.Include(p => p.Category).Include(p => p.Variants).AsQueryable();
        if (!string.IsNullOrWhiteSpace(q)) query = query.Where(p => p.Name.Contains(q) || p.SKU.Contains(q));
        if (categoryId.HasValue) query = query.Where(p => p.CategoryId == categoryId);
        var data = await query.OrderByDescending(p => p.Id).ToListAsync();
        ViewBag.Categories = await _db.Categories.OrderBy(c => c.Name).ToListAsync();
        return View(data);
    }

    // CREATE
    public async Task<IActionResult> Create()
    {
        ViewBag.Categories = await _db.Categories.OrderBy(c => c.Name).ToListAsync();
        return View(new Product { Variants = new List<ProductVariant>() });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Product model, List<ProductVariant> variants)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Categories = await _db.Categories.OrderBy(c => c.Name).ToListAsync();
            return View(model);
        }
        model.Variants = variants?.Where(v => !string.IsNullOrWhiteSpace(v.SKU)).ToList() ?? new();
        _db.Products.Add(model);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    // EDIT
    public async Task<IActionResult> Edit(int id)
    {
        var p = await _db.Products.Include(x => x.Variants).Include(x => x.Media).FirstOrDefaultAsync(x => x.Id == id);
        if (p == null) return NotFound();
        ViewBag.Categories = await _db.Categories.OrderBy(c => c.Name).ToListAsync();
        return View(p);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Product model, List<ProductVariant> variants)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Categories = await _db.Categories.OrderBy(c => c.Name).ToListAsync();
            return View(model);
        }
        var dbProd = await _db.Products.Include(x => x.Variants).FirstAsync(x => x.Id == model.Id);
        dbProd.Name = model.Name; dbProd.Slug = model.Slug; dbProd.SKU = model.SKU;
        dbProd.Description = model.Description; dbProd.BasePrice = model.BasePrice;
        dbProd.IsPublished = model.IsPublished; dbProd.CategoryId = model.CategoryId;

        // sync variants (add/update/remove)
        var posted = variants?.Where(v => !string.IsNullOrWhiteSpace(v.SKU)).ToList() ?? new();
        // remove
        foreach (var v in dbProd.Variants.ToList())
            if (!posted.Any(x => x.Id == v.Id)) _db.ProductVariants.Remove(v);
        // add/update
        foreach (var v in posted)
        {
            if (v.Id == 0) { v.ProductId = dbProd.Id; _db.ProductVariants.Add(v); }
            else
            {
                var dv = dbProd.Variants.First(x => x.Id == v.Id);
                dv.Color = v.Color; dv.Size = v.Size; dv.SKU = v.SKU; dv.Price = v.Price; dv.Stock = v.Stock;
            }
        }

        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var p = await _db.Products.FindAsync(id);
        if (p != null) { _db.Products.Remove(p); await _db.SaveChangesAsync(); }
        return RedirectToAction(nameof(Index));
    }
}
