using FullStackAssignment.Data;
using FullStackAssignment.DTOs;
using FullStackAssignment.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System.IO;

namespace FullStackAssignment.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly IWebHostEnvironment _env;

        public ProductsController(AppDbContext db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }

        // ✅ Get all products (can be public)
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAll()
        {
            var products = await _db.Products.ToListAsync();
            return Ok(products);
        }

        // ✅ Get product by id
        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetById(int id)
        {
            var product = await _db.Products.FindAsync(id);
            if (product == null)
                return NotFound(new { message = "Product not found" });

            return Ok(product);
        }

        // ✅ Add new product (requires authentication if desired)
        [HttpPost]
        // [Authorize] ← فعّليها بعد ما تظبطي التوكين
        public async Task<IActionResult> Create([FromForm] ProductCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            string? fileName = null;

            // 🖼️ حفظ الصورة داخل wwwroot/images
            if (dto.Image != null && dto.Image.Length > 0)
            {
                var imagesPath = Path.Combine(_env.WebRootPath ?? "wwwroot", "images");
                if (!Directory.Exists(imagesPath))
                    Directory.CreateDirectory(imagesPath);

                fileName = $"{Guid.NewGuid()}{Path.GetExtension(dto.Image.FileName)}";
                var fullPath = Path.Combine(imagesPath, fileName);

                using (var stream = System.IO.File.Create(fullPath))
                {
                    await dto.Image.CopyToAsync(stream);
                }
            }

            // 🔢 توليد كود المنتج التلقائي P01, P02, ...
            var code = await GenerateNextProductCode();

            var product = new Product
            {
                Category = dto.Category,
                Name = dto.Name,
                ProductCode = code,
                Price = dto.Price,
                MinimumQuantity = dto.MinimumQuantity,
                DiscountRate = dto.DiscountRate,
                ImageFileName = fileName
            };

            _db.Products.Add(product);
            await _db.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
        }

        // ✅ إنشاء تقرير PDF لكل المنتجات
        [HttpGet("report")]
        [AllowAnonymous] // فعّليها بـ [Authorize] بعدين لو حبيتي
        public async Task<IActionResult> GeneratePdfReport()
        {
            var products = await _db.Products.ToListAsync();

            if (!products.Any())
                return NotFound(new { message = "No products found to generate report" });

            // اسم ملف PDF
            var fileName = $"Products_Report_{DateTime.Now:yyyyMMddHHmmss}.pdf";
            var outputPath = Path.Combine(_env.WebRootPath ?? "wwwroot", "reports");

            if (!Directory.Exists(outputPath))
                Directory.CreateDirectory(outputPath);

            var filePath = Path.Combine(outputPath, fileName);

            // إنشاء التقرير باستخدام QuestPDF
            QuestPDF.Settings.License = LicenseType.Community;

            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(40);
                    page.Size(PageSizes.A4);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(12));

                    page.Header()
    .AlignCenter()
    .PaddingBottom(20)
    .Text("Products Report")
    .FontSize(20)
    .Bold();


                    page.Content().Table(table =>
                    {
                        // الأعمدة
                        table.ColumnsDefinition(columns =>
                        {
                            columns.ConstantColumn(40);  // #
                            columns.RelativeColumn(2);  // Code
                            columns.RelativeColumn(3);  // Name
                            columns.RelativeColumn(2);  // Category
                            columns.RelativeColumn(2);  // Price
                        });

                        // الرأس
                        table.Header(header =>
                        {
                            header.Cell().Text("#").Bold();
                            header.Cell().Text("Code").Bold();
                            header.Cell().Text("Name").Bold();
                            header.Cell().Text("Category").Bold();
                            header.Cell().Text("Price").Bold();
                        });

                        // البيانات
                        int i = 1;
                        foreach (var p in products)
                        {
                            table.Cell().Text(i++.ToString());
                            table.Cell().Text(p.ProductCode ?? "-");
                            table.Cell().Text(p.Name ?? "-");
                            table.Cell().Text(p.Category ?? "-");
                            table.Cell().Text($"{p.Price:C}");
                        }
                    });

                    page.Footer().AlignCenter().Text($"Generated on {DateTime.Now:dd/MM/yyyy HH:mm}");
                });
            });

            // حفظ الـ PDF فعليًا
            document.GeneratePdf(filePath);

            // إرجاع الملف كـ download
            var fileBytes = await System.IO.File.ReadAllBytesAsync(filePath);
            return File(fileBytes, "application/pdf", fileName);
        }

        // ✅ توليد كود المنتج التلقائي
        private async Task<string> GenerateNextProductCode()
        {
            var lastProduct = await _db.Products
                .OrderByDescending(p => p.Id)
                .FirstOrDefaultAsync();

            if (lastProduct == null)
                return "P01";

            var lastCode = lastProduct.ProductCode;
            int number = 1;
            if (!string.IsNullOrEmpty(lastCode) && lastCode.StartsWith("P"))
                int.TryParse(lastCode.Substring(1), out number);

            number++;
            return $"P{number:D2}";
        }
        // ✅ حذف منتج باستخدام الـ ID
        [HttpDelete("{id}")]
        // لازم تكون موجودة
        [Authorize]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _db.Products.FindAsync(id);
            if (product == null)
                return NotFound();

            _db.Products.Remove(product);
            await _db.SaveChangesAsync();

            return NoContent();
        }

    }
}
