using FullStackMVC.Models;
using FullStackMVC.Services;
using Microsoft.AspNetCore.Mvc;

namespace FullStackMVC.Controllers
{
    public class ProductsController : Controller
    {
        private readonly IApiService _api;
        private readonly IConfiguration _config;

        public ProductsController(IApiService api, IConfiguration config)
        {
            _api = api;
            _config = config;
        }

        public async Task<IActionResult> Index()
        {
            var products = await _api.GetProductsAsync();
            // build ImageUrl for each item
            var apiBase = _config["ApiBaseUrl"]?.TrimEnd('/');
            foreach (var p in products)
            {
                // Use ViewBag or add to DTO a computed property if needed in view.
            }
            ViewData["ApiBaseUrl"] = apiBase;
            return View(products);
        }

        [HttpGet]
        public IActionResult Create() => View(new ProductCreateViewModel());

        [HttpPost]
        public async Task<IActionResult> Create(ProductCreateViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var success = await _api.CreateProductAsync(model);
            if (!success)
            {
                ModelState.AddModelError("", "Failed to create product. Make sure you are logged in.");
                return View(model);
            }

            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> ExportPdf()
        {
            var result = await _api.GetProductsPdfAsync();
            if (result == null) return RedirectToAction("Index");
            return File(result.Value.content, "application/pdf", result.Value.fileName);
        }
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _api.DeleteProductAsync(id);
            if (success)
                TempData["Success"] = "Product deleted successfully!";
            else
                TempData["Error"] = "Failed to delete product!";

            return RedirectToAction("Index");
        }


    }
}
