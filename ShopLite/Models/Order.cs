using System;
using System.Collections.Generic;

namespace ShopLite.Models;

public enum OrderStatus { Pending, Paid, Shipping, Completed, Canceled, Refunded }

public class Order
{
    public int Id { get; set; }
    public string? UserId { get; set; }
    public ApplicationUser? User { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public OrderStatus Status { get; set; } = OrderStatus.Pending;
    public string CustomerName { get; set; } = default!;
    public string CustomerPhone { get; set; } = default!;
    public string ShippingAddress { get; set; } = default!;
    public string PaymentMethod { get; set; } = "COD";

    public decimal Subtotal { get; set; }
    public decimal VAT { get; set; }
    public decimal Discount { get; set; }
    public decimal Total { get; set; }
    public string? VoucherCode { get; set; }
    public string? Notes { get; set; }

    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
}

public class OrderItem
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public Order Order { get; set; } = default!;
    public int ProductId { get; set; }
    public string ProductName { get; set; } = default!;
    public int? VariantId { get; set; }
    public string? VariantText { get; set; }
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
}
