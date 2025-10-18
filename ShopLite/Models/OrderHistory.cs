using System;

namespace ShopLite.Models;
public class OrderHistory
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public Order Order { get; set; } = default!;
    public DateTime At { get; set; } = DateTime.UtcNow;
    public string Action { get; set; } = default!; // e.g. "UpdateStatus: Pending -> Paid"
    public string? Note { get; set; }
    public string? ByUserName { get; set; }
}
