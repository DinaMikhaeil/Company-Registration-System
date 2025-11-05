using FullStackMVC.Models;
using FullStackMVC.Services;
using Microsoft.AspNetCore.Mvc;

namespace FullStackMVC.Controllers
{
    public class RegisterController : Controller
    {
        private readonly IApiService _api;

        public RegisterController(IApiService api)
        {
            _api = api;
        }

        [HttpGet]
        public IActionResult Index() => View();

        [HttpPost]
        public async Task<IActionResult> Index(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var success = await _api.RegisterAsync(model);

            if (success)
            {
                TempData["Success"] = "✅ Registered successfully! You can now log in.";
                return RedirectToAction("Login", "Auth");
            }
            else
            {
                TempData["Error"] = "❌ Registration failed. Try again!";
                return View(model);
            }
        }
    }
    }

