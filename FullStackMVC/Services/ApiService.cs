using FullStackMVC.Models;

namespace FullStackMVC.Services
{
    public class ApiService : IApiService
    {
        private readonly IHttpClientFactory _factory;
        private readonly IHttpContextAccessor _httpContext;
        private readonly string _apiBase;

        public ApiService(IHttpClientFactory factory, IHttpContextAccessor httpContext, IConfiguration config)
        {
            _factory = factory;
            _httpContext = httpContext;
            _apiBase = config["ApiBaseUrl"]?.TrimEnd('/') ?? "";
        }

        public async Task<bool> LoginAsync(LoginDto dto)
        {
            var client = _factory.CreateClient("api");
            var resp = await client.PostAsJsonAsync("api/Auth/login", dto);
            if (!resp.IsSuccessStatusCode) return false;

            var result = await resp.Content.ReadFromJsonAsync<LoginResponse>();
            if (result == null) return false;

            _httpContext.HttpContext!.Session.SetString("AccessToken", result.AccessToken);
            _httpContext.HttpContext.Session.SetString("RefreshToken", result.RefreshToken ?? "");

            return true;
        }

        public Task LogoutAsync()
        {
            _httpContext.HttpContext!.Session.Remove("AccessToken");
            _httpContext.HttpContext!.Session.Remove("RefreshToken");
            return Task.CompletedTask;
        }

        public async Task<List<ProductDto>> GetProductsAsync()
        {
            var client = _factory.CreateClient("api");
            return await client.GetFromJsonAsync<List<ProductDto>>("api/Products") ?? new List<ProductDto>();
        }

        public async Task<bool> CreateProductAsync(ProductCreateViewModel model)
        {
            var client = _factory.CreateClient("api");
            using var content = new MultipartFormDataContent();

            // رفع القيم النصية
            content.Add(new StringContent(model.Category ?? ""), "Category");
            content.Add(new StringContent(model.Name ?? ""), "Name");
            content.Add(new StringContent(model.Price.ToString()), "Price");
            content.Add(new StringContent(model.MinimumQuantity.ToString()), "MinimumQuantity");
            content.Add(new StringContent(model.DiscountRate.ToString()), "DiscountRate");

            // رفع الصورة (لو موجودة)
            if (model.Image != null && model.Image.Length > 0)
            {
                 var ms = new MemoryStream();
                await model.Image.CopyToAsync(ms);
                ms.Position = 0; // مهم جدًا عشان يقرأ من البداية

                var fileContent = new StreamContent(ms);
                fileContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(model.Image.ContentType);
                content.Add(fileContent, "Image", model.Image.FileName);

                // ⚠️ ملاحظة: متقفليش ms هنا (اتقفل تلقائي بعد الإرسال)
            }

            var resp = await client.PostAsync("api/Products", content);
            return resp.IsSuccessStatusCode;
        }

        public async Task<(byte[] content, string fileName)?> GetProductsPdfAsync()
        {
            var client = _factory.CreateClient("api");
            var resp = await client.GetAsync("api/Products/report");
            if (!resp.IsSuccessStatusCode) return null;

            var bytes = await resp.Content.ReadAsByteArrayAsync();
            var fileName = resp.Content.Headers.ContentDisposition?.FileName?.Trim('"')
                           ?? $"Products_Report_{System.DateTime.Now:yyyyMMddHHmmss}.pdf";
            return (bytes, fileName);
        }
        public async Task<bool> DeleteProductAsync(int id)
        {
            var client = _factory.CreateClient("api");
            var resp = await client.DeleteAsync($"api/Products/{id}");
            return resp.IsSuccessStatusCode;
        }
        public async Task<bool> RegisterAsync(RegisterViewModel model)
        {
            var client = _factory.CreateClient("api");
            var response = await client.PostAsJsonAsync("api/Register", model);
            return response.IsSuccessStatusCode;
        }

    }

}
