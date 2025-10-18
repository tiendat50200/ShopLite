using System;
using System.ComponentModel.DataAnnotations;

namespace ShopLite.Models;
public enum VoucherType { Percent, FixedAmount }

public class Voucher
{
    public int Id { get; set; }
    [Required, MaxLength(50)] public string Code { get; set; } = default!;
    public VoucherType Type { get; set; }
    public decimal Value { get; set; }          // % hoặc số tiền
    public decimal? MinOrderTotal { get; set; } // điều kiện
    public DateTime StartAt { get; set; }
    public DateTime EndAt { get; set; }
    public decimal? MaxDiscount { get; set; }     // trần giảm
    public int? PerUserLimit { get; set; }        // giới hạn theo user

    public bool IsActive { get; set; } = true;
    public int? UsageLimit { get; set; }
    public int Used { get; set; }
}
