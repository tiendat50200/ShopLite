using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShopLite.Data;
using ShopLite.Models;

namespace ShopLite.Areas.Admin.Controllers;
[Area("Admin")]
[Authorize(Roles = "Admin")]
public class CustomersController : Controller
{
    private readonly AppDbContext _db;
    public CustomersController(AppDbContext db) { _db = db; }

    public async Task<IActionResult> Index(string? q)
    {
        var query = _db.Users.AsQueryable();
        if (!string.IsNullOrWhiteSpace(q)) query = query.Where(u => u.Email!.Contains(q) || u.UserName!.Contains(q) || u.FullName!.Contains(q));
        var users = await query.OrderBy(u => u.Email).Take(500).ToListAsync();
        return View(users);
    }

    public async Task<IActionResult> Detail(string id)
    {
        var u = await _db.Users.FirstOrDefaultAsync(x => x.Id == id);
        if (u == null) return NotFound();
        var orders = await _db.Orders.Where(o => o.UserId == id).OrderByDescending(o => o.Id).ToListAsync();
        ViewBag.Orders = orders;
        return View(u);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(string id, string? fullName, string? phone)
    {
        var u = await _db.Users.FirstOrDefaultAsync(x => x.Id == id);
        if (u == null) return NotFound();
        u.FullName = fullName ?? u.FullName;
        u.PhoneNumber = phone ?? u.PhoneNumber;
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Detail), new { id });
    }
}
