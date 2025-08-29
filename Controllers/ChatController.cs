using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ChatApp.Models;
using Microsoft.AspNetCore.Identity;

namespace ChatApp.Controllers
{
    [Authorize]
    public class ChatController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public ChatController(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public IActionResult Private()
        {
            var users = _userManager.Users.ToList();
            return View(users);
        }

        public IActionResult PrivateChat(string id)
        {
            ViewBag.ReceiverId = id;
            return View();
        }


        public IActionResult Index() => View();
    }
}

