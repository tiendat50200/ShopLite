using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ShopLite.Models;
public class Product
{
    public int Id { get; set; }
    [Required, MaxLength(180)]
    public string Name { get; set; } = default!;
    [MaxLength(180)]
    public string? Slug { get; set; }
    [MaxLength(50)]
    public string SKU { get; set; } = default!;
    public string? Description { get; set; }
    public decimal BasePrice { get; set; }
    public bool IsPublished { get; set; } = true;

    public int CategoryId { get; set; }
    public Category Category { get; set; } = default!;

    public ICollection<ProductVariant> Variants { get; set; } = new List<ProductVariant>();
    public ICollection<Media> Media { get; set; } = new List<Media>();
    public ICollection<Review> Reviews { get; set; } = new List<Review>();
    public double AvgRating { get; set; }
    public int RatingCount { get; set; }

}
