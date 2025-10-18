using ShopLite.ViewModels;

namespace ShopLite.Services;
public interface ICartService
{
    void Add(int productId, int? variantId, int quantity);
    void Update(int productId, int? variantId, int quantity);
    void Remove(int productId, int? variantId);
    CartVM GetCart();
    void Clear();
}
