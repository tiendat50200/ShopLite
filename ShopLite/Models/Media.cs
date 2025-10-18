using System;
using System.ComponentModel.DataAnnotations;

namespace ShopLite.Models
{
    public class Media
    {
        public int Id { get; set; }

        // Đường dẫn tuyệt đối (CDN) hoặc tương đối (wwwroot/uploads/...)
        [Required, MaxLength(2048)]
        public string Url { get; set; } = default!;

        // Loại nội dung: "image", "video", "file"...
        [MaxLength(50)]
        public string? MediaType { get; set; }

        // Mô tả/alt text cho SEO
        [MaxLength(255)]
        public string? Alt { get; set; }

        // Đánh dấu ảnh chính của sản phẩm (nếu dùng)
        public bool IsPrimary { get; set; }

        // Gắn với sản phẩm (nếu bạn lưu media của sản phẩm)
        public int? ProductId { get; set; }
        // Không bắt buộc phải có navigation ở phía Product, nên giữ nguyên các file khác
        public Product? Product { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
