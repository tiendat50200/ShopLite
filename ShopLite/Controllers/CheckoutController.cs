using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShopLite.Data;
using ShopLite.Models;
using ShopLite.Services;
using ShopLite.ViewModels;

namespace ShopLite.Controllers;
public class CheckoutController : Controller
{
    private readonly ICartService _cart;
    private readonly IPricingService _pricing;
    private readonly IInventoryService _inv;
    private readonly AppDbContext _db;

    public CheckoutController(ICartService cart, IPricingService pricing, IInventoryService inv, AppDbContext db)
    {
        _cart = cart; _pricing = pricing; _inv = inv; _db = db;
    }

    [HttpGet]
    public IActionResult Index() => View(new CheckoutInput());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> PlaceOrder(CheckoutInput input)
    {
        if (!ModelState.IsValid) return View("Index", input);
        var cart = _cart.GetCart();
        if (!cart.Items.Any()) { ModelState.AddModelError("", "Giỏ hàng trống"); return View("Index", input); }

        var priced = await _pricing.PriceAsync(cart, input.VoucherCode);

        // Transaction + retry nhẹ khi xung đột
        const int MAX_RETRY = 2;
        for (int attempt = 0; attempt <= MAX_RETRY; attempt++)
        {
            using var trx = await _db.Database.BeginTransactionAsync();
            try
            {
                // kiểm kho và trừ ngay trong 1 vòng
                foreach (var it in cart.Items.Values)
                {
                    var v = await _db.ProductVariants.FirstOrDefaultAsync(x => x.Id == it.VariantId);
                    if (v == null || v.Stock < it.Quantity)
                    {
                        ModelState.AddModelError("", $"Hết hàng: {it.Name} ({it.VariantText})");
                        return View("Index", input);
                    }
                    v.Stock -= it.Quantity; // có RowVersion bảo vệ
                    _db.ProductVariants.Update(v);
                }

                var order = new Order
                {
                    UserId = User?.Identity?.IsAuthenticated == true
                        ? _db.Users.First(u => u.UserName == User.Identity!.Name).Id : null,
                    CustomerName = input.FullName,
                    CustomerPhone = input.Phone,
                    ShippingAddress = input.Address,
                    PaymentMethod = input.PaymentMethod,
                    Status = OrderStatus.Pending,
                    Subtotal = priced.Subtotal,
                    VAT = priced.VAT,
                    Discount = priced.Discount,
                    Total = priced.Total,
                    VoucherCode = priced.VoucherCode,
                    Notes = input.Notes
                };

                foreach (var it in cart.Items.Values)
                    order.Items.Add(new OrderItem
                    {
                        ProductId = it.ProductId,
                        ProductName = it.Name,
                        VariantId = it.VariantId,
                        VariantText = it.VariantText,
                        UnitPrice = it.UnitPrice,
                        Quantity = it.Quantity
                    });

                if (!string.IsNullOrWhiteSpace(priced.VoucherCode))
                {
                    var vch = await _db.Vouchers.FirstAsync(x => x.Code == priced.VoucherCode);
                    vch.Used += 1;
                }

                _db.Orders.Add(order);
                await _db.SaveChangesAsync();
                await trx.CommitAsync();

                _cart.Clear();
                return RedirectToAction("Success", new { id = order.Id });
            }
            catch (DbUpdateConcurrencyException) // xung đột kho
            {
                await trx.RollbackAsync();
                if (attempt == MAX_RETRY)
                {
                    ModelState.AddModelError("", "Số lượng vừa thay đổi do có đơn khác. Vui lòng thử lại.");
                    return View("Index", input);
                }
            }
            catch
            {
                await trx.RollbackAsync();
                throw;
            }
        }
        // không bao giờ tới đây
        return View("Index", input);
    }
}
