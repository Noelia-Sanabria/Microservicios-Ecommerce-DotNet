using Order.Application.DTOs;

namespace Order.Application.Services
{
    public interface IProductService
    {
        Task<ProductDto?> GetProductByIdAsync(int id);

        Task<bool> UpdateProductAsync(
            int id,
            ProductRequestDto product);
    }
}