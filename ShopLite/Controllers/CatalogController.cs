using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShopLite.Data;

namespace ShopLite.Controllers;
public class CatalogController : Controller
{
    private readonly AppDbContext _db;
    public CatalogController(AppDbContext db) { _db = db; }

    public async Task<IActionResult> Index(
    int? categoryId, string? q,
    decimal? minPrice, decimal? maxPrice,
    string? color, string? size,
    string sort = "new", int page = 1, int pageSize = 12)
    {
        var query = _db.Products
            .Include(p => p.Category)
            .Include(p => p.Variants)
            .AsQueryable();

        if (categoryId.HasValue) query = query.Where(p => p.CategoryId == categoryId);
        if (!string.IsNullOrWhiteSpace(q)) query = query.Where(p => p.Name.Contains(q) || p.SKU.Contains(q));

        // lọc theo biến thể
        if (!string.IsNullOrWhiteSpace(color))
            query = query.Where(p => p.Variants.Any(v => v.Color == color));
        if (!string.IsNullOrWhiteSpace(size))
            query = query.Where(p => p.Variants.Any(v => v.Size == size));

        // lọc theo giá: lấy min theo variant
        if (minPrice.HasValue) query = query.Where(p => p.Variants.Any(v => v.Price >= minPrice));
        if (maxPrice.HasValue) query = query.Where(p => p.Variants.Any(v => v.Price <= maxPrice));

        // sort
        query = sort switch
        {
            "price_asc" => query.OrderBy(p => p.Variants.Min(v => v.Price)),
            "price_desc" => query.OrderByDescending(p => p.Variants.Min(v => v.Price)),
            "name" => query.OrderBy(p => p.Name),
            _ => query.OrderByDescending(p => p.Id) // new
        };

        var total = await query.CountAsync();
        var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

        ViewBag.Total = total; ViewBag.Page = page; ViewBag.PageSize = pageSize;
        ViewBag.Filters = new { categoryId, q, minPrice, maxPrice, color, size, sort };
        return View(items);
    }
}
