using System.ComponentModel.DataAnnotations;

namespace ShopLite.Models;
public class ProductVariant
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public Product Product { get; set; } = default!;
    [MaxLength(30)] public string? Color { get; set; }
    [MaxLength(30)] public string? Size { get; set; }
    [MaxLength(50)] public string SKU { get; set; } = default!;
    public decimal Price { get; set; }
    public int Stock { get; set; } // tồn kho cho biến thể
    [Timestamp]
    public byte[] RowVersion { get; set; } = Array.Empty<byte>();

}
