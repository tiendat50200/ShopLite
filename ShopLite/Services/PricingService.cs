using Microsoft.EntityFrameworkCore;
using ShopLite.Data;
using ShopLite.Models;
using ShopLite.ViewModels;

namespace ShopLite.Services
{
    public class PricingService : IPricingService
    {
        private readonly AppDbContext _db;
        private readonly IConfiguration _cfg;
        public PricingService(AppDbContext db, IConfiguration cfg) { _db = db; _cfg = cfg; }

        public async Task<PricedCartVM> PriceAsync(CartVM cart, string? voucherCode)
        {
            var vm = new PricedCartVM(cart);

            voucherCode = string.IsNullOrWhiteSpace(voucherCode) ? null : voucherCode.Trim().ToUpperInvariant();

            // Tạm tính
            vm.Subtotal = cart.Items.Values.Sum(i => i.UnitPrice * i.Quantity);

            // VAT: làm tròn 0 chữ số, AwayFromZero
            var vatRate = (decimal)_cfg.GetValue<double>("VAT", 0.0); // mặc định 0 nếu chưa cấu hình
            vm.VAT = Math.Round(vm.Subtotal * vatRate, 0, MidpointRounding.AwayFromZero);

            // Voucher (nếu có)
            if (!string.IsNullOrWhiteSpace(voucherCode))
            {
                var now = DateTime.UtcNow;
                var v = await _db.Vouchers.FirstOrDefaultAsync(x =>
                    x.Code == voucherCode &&
                    x.IsActive &&
                    x.StartAt <= now &&
                    x.EndAt >= now &&
                    (x.UsageLimit == null || x.Used < x.UsageLimit));

                if (v != null && (v.MinOrderTotal == null || vm.Subtotal >= v.MinOrderTotal))
                {
                    vm.VoucherCode = v.Code;

                    // Tính discount theo loại
                    vm.Discount = v.Type == VoucherType.Percent
                        ? vm.Subtotal * v.Value
                        : v.Value;

                    // Áp dụng trần giảm giá (nếu có)
                    if (v.MaxDiscount.HasValue)
                        vm.Discount = Math.Min(vm.Discount, v.MaxDiscount.Value);

                    // Không vượt quá Subtotal
                    vm.Discount = Math.Min(vm.Discount, vm.Subtotal);

                    // Làm tròn tiền giảm: 0 chữ số, AwayFromZero
                    vm.Discount = Math.Round(vm.Discount, 0, MidpointRounding.AwayFromZero);
                }
            }

            // Tổng cộng
            vm.Total = vm.Subtotal + vm.VAT - vm.Discount;

            return vm;
        }
    }
}
