using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using ShopLite.Data;

namespace ShopLite.Areas.Admin.Controllers;
[Area("Admin")]
[Authorize(Roles = "Admin")]
public class DashboardController : Controller
{
    private readonly AppDbContext _db;
    private readonly IConfiguration _cfg;
    public DashboardController(AppDbContext db, IConfiguration cfg) { _db = db; _cfg = cfg; }

    public async Task<IActionResult> Index()
    {
        var today = DateTime.UtcNow.Date;
        var start30 = today.AddDays(-29);

        var revenue30 = await _db.Orders
            .Where(o => o.CreatedAt >= start30 && o.Status != Models.OrderStatus.Canceled && o.Status != Models.OrderStatus.Refunded)
            .GroupBy(o => o.CreatedAt.Date)
            .Select(g => new { Date = g.Key, Total = g.Sum(x => x.Total) })
            .OrderBy(x => x.Date).ToListAsync();

        var topProducts = await _db.OrderItems
            .Where(i => _db.Orders.Any(o => o.Id == i.OrderId && o.Status != Models.OrderStatus.Canceled && o.Status != Models.OrderStatus.Refunded))
            .GroupBy(i => new { i.ProductId, i.ProductName })
            .Select(g => new { g.Key.ProductId, g.Key.ProductName, Qty = g.Sum(x => x.Quantity) })
            .OrderByDescending(x => x.Qty).Take(10).ToListAsync();

        // dùng cấu hình thay vì số 5 cứng
        var lowThreshold = _cfg.GetValue<int>("Inventory:LowStockThreshold", 5);
        var lowStocks = await _db.ProductVariants
            .Where(v => v.Stock <= lowThreshold)
            .OrderBy(v => v.Stock).Take(20).ToListAsync();

        ViewBag.Revenue30 = revenue30;
        ViewBag.TopProducts = topProducts;
        ViewBag.LowStocks = lowStocks;
        return View();
    }
}
