using System;
using System.ComponentModel.DataAnnotations;

namespace ShopLite.Models
{
    public class Review
    {
        public int Id { get; set; }

        // Bắt buộc gắn với Product
        [Required]
        public int ProductId { get; set; }
        public Product Product { get; set; } = default!;

        // Người đánh giá (Identity)
        [Required]
        public string UserId { get; set; } = default!;
        public ApplicationUser User { get; set; } = default!;

        // Điểm đánh giá 1..5
        [Range(1, 5)]
        public int Rating { get; set; }

        // Nội dung đánh giá
        [MaxLength(2000)]
        public string? Comment { get; set; }

        // Đánh dấu đã duyệt (nếu bạn có moderation)
        public bool IsApproved { get; set; } = true;

        // Liên kết đơn hàng (tuỳ chọn) để xác minh đã mua
        public int? OrderItemId { get; set; }
        public OrderItem? OrderItem { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
