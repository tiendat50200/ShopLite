using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ShopLite.Models;
public class Category
{
    public int Id { get; set; }
    [Required, MaxLength(120)]
    public string Name { get; set; } = default!;
    [MaxLength(160)]
    public string? Slug { get; set; }
    public int? ParentId { get; set; }
    public Category? Parent { get; set; }
    public ICollection<Category>? Children { get; set; }
    public ICollection<Product>? Products { get; set; }
}
