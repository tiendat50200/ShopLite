using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShopLite.Data;

namespace ShopLite.Controllers;

[Authorize]
public class OrdersController : Controller
{
    private readonly AppDbContext _db;
    public OrdersController(AppDbContext db) { _db = db; }

    public async Task<IActionResult> My()
    {
        var uid = _db.Users.First(u => u.UserName == User.Identity!.Name!).Id;
        var list = await _db.Orders.Where(o => o.UserId == uid).OrderByDescending(o => o.Id).ToListAsync();
        return View(list);
    }

    public async Task<IActionResult> Detail(int id)
    {
        var uid = _db.Users.First(u => u.UserName == User.Identity!.Name!).Id;
        var o = await _db.Orders.Include(x => x.Items).FirstOrDefaultAsync(x => x.Id == id && x.UserId == uid);
        return o == null ? NotFound() : View(o);
    }
}
