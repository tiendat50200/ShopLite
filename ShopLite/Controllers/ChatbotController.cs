using Microsoft.AspNetCore.Mvc;

namespace ShopLite.Controllers;

public class ChatbotController : Controller
{
    [HttpPost]
    public IActionResult Ask(string q)
    {
        if (string.IsNullOrWhiteSpace(q)) return Json(new { reply = "Bạn cần mô tả nhu cầu (ví dụ: áo thun màu đen size M < 300k)" });
        q = q.ToLower();
        var route = "/Catalog?";

        if (q.Contains("nữ")) route += "categoryId=2&"; // ví dụ: Id danh mục seed "Nữ"
        if (q.Contains("nam")) route += "categoryId=1&";

        if (q.Contains("đen") || q.Contains("black")) route += "q=đen&";
        if (q.Contains("trắng") || q.Contains("white")) route += "q=trắng&";
        if (q.Contains("áo thun")) route += "q=áo thun&";
        if (q.Contains("<") || q.Contains("dưới") || q.Contains("<=")) route += "q=<=300000&"; // demo: bạn sẽ thay bằng filter chuẩn

        return Json(new
        {
            reply = "Mình đã lọc theo nhu cầu của bạn. Bấm để xem.",
            url = route.TrimEnd('&', '?')
        });
    }
}
