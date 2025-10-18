using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShopLite.Data;
using ShopLite.Models;
using ShopLite.Services;

namespace ShopLite.Areas.Admin.Controllers;
[Area("Admin")]
[Authorize(Roles = "Admin")]
public class OrdersController : Controller
{
    private readonly AppDbContext _db;
    private readonly IInventoryService _inv;
    public OrdersController(AppDbContext db, IInventoryService inv) { _db = db; _inv = inv; }

    public async Task<IActionResult> Index(string? status)
    {
        var query = _db.Orders.Include(o => o.Items).OrderByDescending(o => o.Id).AsQueryable();
        if (Enum.TryParse<OrderStatus>(status, true, out var s)) query = query.Where(o => o.Status == s);
        return View(await query.Take(500).ToListAsync());
    }

    public async Task<IActionResult> Detail(int id)
    {
        var o = await _db.Orders.Include(x => x.Items).FirstOrDefaultAsync(x => x.Id == id);
        return o == null ? NotFound() : View(o);
    }

    [HttpPost]
    public async Task<IActionResult> UpdateStatus(int id, OrderStatus status, string? note)
    {
        var o = await _db.Orders.Include(x => x.Items).FirstOrDefaultAsync(x => x.Id == id);
        if (o == null) return NotFound();

        var prev = o.Status;

        if ((prev == OrderStatus.Completed) && status == OrderStatus.Refunded)
        {
            // tuỳ chính sách, có thể cho phép; nếu không:
            TempData["Err"] = "Đơn đã hoàn tất, cần quy trình RMA trước khi hoàn tiền.";
            return RedirectToAction(nameof(Detail), new { id });
        }

        o.Status = status;
        if (!string.IsNullOrWhiteSpace(note)) o.Notes = (o.Notes == null ? "" : o.Notes + "\n") + $"[{DateTime.UtcNow:yyyy-MM-dd HH:mm}] {note}";
        await _db.SaveChangesAsync();

        // hoàn kho nếu hủy/hoàn tiền (và trước đó chưa hoàn)
        if ((status == OrderStatus.Canceled || status == OrderStatus.Refunded) && (prev != OrderStatus.Canceled && prev != OrderStatus.Refunded))
        {
            foreach (var it in o.Items)
                if (it.VariantId.HasValue) await _inv.RollbackAsync(it.ProductId, it.VariantId, it.Quantity);
        }

        _db.OrderHistories.Add(new OrderHistory
        {
            OrderId = o.Id,
            Action = $"UpdateStatus: {prev} -> {status}",
            Note = note,
            ByUserName = User?.Identity?.Name
        });
        await _db.SaveChangesAsync();

        return RedirectToAction(nameof(Detail), new { id });
    }
}
