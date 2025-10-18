using Microsoft.AspNetCore.Mvc;
using ShopLite.Services;

namespace ShopLite.Controllers;
public class CartController : Controller
{
    private readonly ICartService _cart;
    public CartController(ICartService cart) { _cart = cart; }

    [HttpPost]
    public IActionResult Add(int productId, int? variantId, int quantity = 1)
    {
        _cart.Add(productId, variantId, quantity);
        return RedirectToAction("Index");
    }

    public IActionResult Index()
    {
        var cart = _cart.GetCart();
        return View(cart);
    }

    [HttpPost]
    public IActionResult Update(int productId, int? variantId, int quantity)
    {
        _cart.Update(productId, variantId, quantity);
        return RedirectToAction("Index");
    }

    [HttpPost]
    public IActionResult Remove(int productId, int? variantId)
    {
        _cart.Remove(productId, variantId);
        return RedirectToAction("Index");
    }
}
