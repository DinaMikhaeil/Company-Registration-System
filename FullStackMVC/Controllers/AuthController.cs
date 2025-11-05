using FullStackMVC.Models;
using FullStackMVC.Services;
using Microsoft.AspNetCore.Mvc;

namespace FullStackMVC.Controllers
{
    public class AuthController : Controller
    {
        private readonly IApiService _api;

        public AuthController(IApiService api) => _api = api;

        [HttpGet]
        public IActionResult Login(string returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginDto dto, string returnUrl = null)
        {
            if (!ModelState.IsValid) return View(dto);

            var ok = await _api.LoginAsync(dto);
            if (!ok)
            {
                ModelState.AddModelError("", "Invalid credentials");
                return View(dto);
            }

            if (!string.IsNullOrEmpty(returnUrl)) return Redirect(returnUrl);
            return RedirectToAction("Index", "Products");
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await _api.LogoutAsync();
            return RedirectToAction("Login");
        }
    }
}
