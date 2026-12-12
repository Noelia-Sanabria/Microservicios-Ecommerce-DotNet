using AutoMapper;
using Product.Application.Dtos;
using Product.Application.DTOs;
using Product.Domain.Interfaces;

namespace Product.Application.UseCases
{
    public class UpdateProduct
    {
        private readonly IProductRepository _repository;
        private readonly IMapper _mapper;

        public UpdateProduct(
            IProductRepository repository,
            IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<ProductDto?> ExecuteAsync(
            int id,
            ProductRequestDto request)
        {
            var product = await _repository.GetByIdAsync(id);

            if (product == null || product.IsDeleted)
            {
                return null;
            }

            _mapper.Map(request, product);

            var updatedProduct =
                await _repository.UpdateAsync(product);

            return _mapper.Map<ProductDto>(updatedProduct);
        }
    }
}