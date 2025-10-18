using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShopLite.Data;
using ShopLite.Models;
using System.ComponentModel.DataAnnotations;

namespace ShopLite.Controllers;

public class ReviewInput
{
    public int ProductId { get; set; }
    [Range(1, 5)] public int Rating { get; set; }
    [MaxLength(1000)] public string? Comment { get; set; }
}

[Authorize]
public class ReviewsController : Controller
{
    private readonly AppDbContext _db;
    public ReviewsController(AppDbContext db) { _db = db; }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ReviewInput input)
    {
        var uid = _db.Users.First(u => u.UserName == User.Identity!.Name!).Id;
        // check đã mua
        var hasBought = await _db.Orders.Include(o => o.Items)
            .AnyAsync(o => o.UserId == uid && o.Items.Any(i => i.ProductId == input.ProductId) && o.Status != OrderStatus.Canceled);
        if (!hasBought) { TempData["Err"] = "Bạn cần mua sản phẩm trước khi đánh giá."; return RedirectToAction("Detail", "Catalog", new { id = input.ProductId }); }

        _db.Reviews.Add(new Review
        {
            ProductId = input.ProductId,
            Rating = input.Rating,
            Comment = input.Comment,
            UserId = uid,
            CreatedAt = DateTime.UtcNow
        });
        await _db.SaveChangesAsync();

        var p = await _db.Products.Include(x => x.Reviews).FirstAsync(x => x.Id == input.ProductId);
        p.RatingCount = p.Reviews.Count;
        p.AvgRating = Math.Round(p.Reviews.Average(r => r.Rating), 2);
        await _db.SaveChangesAsync();

        return RedirectToAction("Detail", "Catalog", new { id = input.ProductId });
    }
}
