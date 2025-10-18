using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using ShopLite.Data;
using ShopLite.ViewModels;

namespace ShopLite.Services;
public class CartService : ICartService
{
    private readonly IHttpContextAccessor _http;
    private readonly AppDbContext _db;
    const string CART_KEY = "CART_V1";

    public CartService(IHttpContextAccessor? http, AppDbContext db)
    {
        _http = http ?? new HttpContextAccessor();
        _db = db;
    }

    public void Add(int productId, int? variantId, int quantity)
    {
        var cart = GetCartInternal();
        var key = $"{productId}:{variantId?.ToString() ?? "x"}";
        if (cart.Items.TryGetValue(key, out var item))
            item.Quantity += quantity;
        else
        {
            var prod = _db.Products.Include(p => p.Variants).First(p => p.Id == productId);
            var price = variantId.HasValue
                ? prod.Variants.First(v => v.Id == variantId).Price
                : prod.BasePrice;
            cart.Items[key] = new CartItemVM
            {
                ProductId = productId,
                VariantId = variantId,
                Name = prod.Name,
                VariantText = variantId.HasValue ? prod.Variants.First(v => v.Id == variantId).Size + "/" + prod.Variants.First(v => v.Id == variantId).Color : null,
                UnitPrice = price,
                Quantity = quantity
            };
        }
        Save(cart);
    }

    public void Update(int productId, int? variantId, int quantity)
    {
        var cart = GetCartInternal();
        var key = $"{productId}:{variantId?.ToString() ?? "x"}";
        if (cart.Items.ContainsKey(key))
        {
            if (quantity <= 0) cart.Items.Remove(key);
            else cart.Items[key].Quantity = quantity;
        }
        Save(cart);
    }

    public void Remove(int productId, int? variantId)
    {
        var cart = GetCartInternal();
        cart.Items.Remove($"{productId}:{variantId?.ToString() ?? "x"}");
        Save(cart);
    }

    public CartVM GetCart() => GetCartInternal();

    public void Clear()
    {
        Save(new CartVM());
    }

    private CartVM GetCartInternal()
    {
        var json = _http.HttpContext!.Session.GetString(CART_KEY);
        return string.IsNullOrEmpty(json) ? new CartVM() : System.Text.Json.JsonSerializer.Deserialize<CartVM>(json)!;
    }

    private void Save(CartVM vm)
    {
        var json = System.Text.Json.JsonSerializer.Serialize(vm);
        _http.HttpContext!.Session.SetString(CART_KEY, json);
    }
}
