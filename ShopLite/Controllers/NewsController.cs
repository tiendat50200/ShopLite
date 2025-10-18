using Microsoft.AspNetCore.Mvc;

namespace ShopLite.Controllers;
public class NewsController : Controller
{
    public IActionResult Index() => View();   // danh sách tin tĩnh/mock
    public IActionResult Detail(int id) => View(); // chi tiết mock
}
