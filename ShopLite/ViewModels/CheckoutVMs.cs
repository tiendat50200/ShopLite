using System.ComponentModel.DataAnnotations;

namespace ShopLite.ViewModels;
public class CheckoutInput
{
    [Required] public string FullName { get; set; } = default!;
    [Required] public string Phone { get; set; } = default!;
    [Required] public string Address { get; set; } = default!;
    [Required] public string PaymentMethod { get; set; } = "COD";
    public string? VoucherCode { get; set; }
    public string? Notes { get; set; }
}
