using FullStackMVC.Models;

namespace FullStackMVC.Services
{
    public interface IApiService
    {
        Task<bool> LoginAsync(LoginDto dto);
        Task LogoutAsync();
        Task<List<ProductDto>> GetProductsAsync();
        Task<bool> CreateProductAsync(ProductCreateViewModel model);
        Task<(byte[] content, string fileName)?> GetProductsPdfAsync();
        Task<bool> DeleteProductAsync(int id);
        Task<bool> RegisterAsync(RegisterViewModel model);

    }
}
