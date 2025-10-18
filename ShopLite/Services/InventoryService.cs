using Microsoft.EntityFrameworkCore;
using ShopLite.Data;

namespace ShopLite.Services;
public class InventoryService : IInventoryService
{
    private readonly AppDbContext _db;
    public InventoryService(AppDbContext db) { _db = db; }

    public async Task<bool> TryDeductAsync(int productId, int? variantId, int quantity)
    {
        if (variantId.HasValue)
        {
            var v = await _db.ProductVariants.FirstAsync(x => x.Id == variantId.Value);
            if (v.Stock < quantity) return false;
            v.Stock -= quantity;
        }
        else
        {
            // Nếu không dùng biến thể, có thể lưu Stock ở Product. Ở đây ta dùng Variant nên bỏ qua.
            return false;
        }
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task RollbackAsync(int productId, int? variantId, int quantity)
    {
        if (!variantId.HasValue) return;
        var v = await _db.ProductVariants.FirstAsync(x => x.Id == variantId.Value);
        v.Stock += quantity;
        await _db.SaveChangesAsync();
    }
}