using ShopLite.ViewModels;

namespace ShopLite.Services;
public interface IPricingService
{
    Task<PricedCartVM> PriceAsync(CartVM cart, string? voucherCode);
}