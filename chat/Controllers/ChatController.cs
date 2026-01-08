using Microsoft.AspNetCore.Mvc;

namespace chat.Controllers
{
    public class ChatController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}

