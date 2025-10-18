using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShopLite.Data;
using ShopLite.Models;

namespace ShopLite.Areas.Admin.Controllers;
[Area("Admin")]
[Authorize(Roles = "Admin")]
public class VouchersController : Controller
{
    private readonly AppDbContext _db;
    public VouchersController(AppDbContext db) { _db = db; }

    public async Task<IActionResult> Index(string? q)
    {
        var query = _db.Vouchers.AsQueryable();
        if (!string.IsNullOrWhiteSpace(q)) query = query.Where(x => x.Code.Contains(q));
        var list = await query.OrderByDescending(x => x.Id).ToListAsync();
        return View(list);
    }

    public IActionResult Create() => View(new Voucher { StartAt = DateTime.UtcNow, EndAt = DateTime.UtcNow.AddMonths(1), Type = VoucherType.Percent, Value = 0.1m, IsActive = true });

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Voucher m)
    {
        if (!ModelState.IsValid) return View(m);
        _db.Vouchers.Add(m); await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var v = await _db.Vouchers.FindAsync(id);
        return v == null ? NotFound() : View(v);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Voucher m)
    {
        if (!ModelState.IsValid) return View(m);
        _db.Vouchers.Update(m); await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var v = await _db.Vouchers.FindAsync(id);
        if (v != null) { _db.Vouchers.Remove(v); await _db.SaveChangesAsync(); }
        return RedirectToAction(nameof(Index));
    }
}
