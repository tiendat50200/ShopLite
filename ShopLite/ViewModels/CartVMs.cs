namespace ShopLite.ViewModels;
public class CartItemVM
{
    public int ProductId { get; set; }
    public int? VariantId { get; set; }
    public string Name { get; set; } = default!;
    public string? VariantText { get; set; }
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
}
public class CartVM
{
    public Dictionary<string, CartItemVM> Items { get; set; } = new();
}
public class PricedCartVM : CartVM
{
    public PricedCartVM() { }
    public PricedCartVM(CartVM c) { Items = c.Items; }
    public decimal Subtotal { get; set; }
    public decimal VAT { get; set; }
    public decimal Discount { get; set; }
    public string? VoucherCode { get; set; }
    public decimal Total { get; set; }
}
