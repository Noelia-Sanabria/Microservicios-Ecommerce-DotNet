using ProductEntity = Product.Domain.Entities.Product;

namespace Product.Domain.Interfaces
{
    public interface IProductRepository
    {
        Task<ProductEntity> CreateAsync(ProductEntity product);

        Task<bool> DeleteAsync(int id);

        Task<List<ProductEntity>> GetAsync();

        Task<ProductEntity?> GetByIdAsync(int id);

        Task<ProductEntity> UpdateAsync(ProductEntity product);
    }
}