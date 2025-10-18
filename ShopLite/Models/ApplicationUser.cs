using Microsoft.AspNetCore.Identity;

namespace ShopLite.Models;
public class ApplicationUser : IdentityUser
{
    public string? FullName { get; set; }

    public CustomerProfile? Profile { get; set; }
}
