using Product.Domain.Interfaces;

namespace Product.Application.UseCases
{
    public class DeleteProduct
    {
        private readonly IProductRepository _repository;

        public DeleteProduct(IProductRepository repository)
        {
            _repository = repository;
        }

        public async Task<bool> ExecuteAsync(int id)
        {
            var product = await _repository.GetByIdAsync(id);

            if (product == null || product.IsDeleted)
            {
                return false;
            }

            return await _repository.DeleteAsync(id);
        }
    }
}