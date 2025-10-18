using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShopLite.Models
{
    // Hồ sơ khách hàng 1-1 với ApplicationUser (IdentityUser)
    public class CustomerProfile
    {
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = default!;

        // Navigation về ApplicationUser
        public ApplicationUser User { get; set; } = default!;

        // Các thông tin hồ sơ (tuỳ thuộc bạn dùng trường nào trong UI)
        [MaxLength(255)]
        public string? FullName { get; set; }

        [MaxLength(255)]
        public string? Address { get; set; }

        [MaxLength(100)]
        public string? City { get; set; }

        [MaxLength(100)]
        public string? District { get; set; }

        [MaxLength(20)]
        public string? PostalCode { get; set; }

        [MaxLength(20)]
        public string? Phone { get; set; }

        public DateTime? BirthDate { get; set; }

        // Điểm tích luỹ (nếu bạn có chức năng loyalty)
        public int LoyaltyPoints { get; set; }
    }
}
