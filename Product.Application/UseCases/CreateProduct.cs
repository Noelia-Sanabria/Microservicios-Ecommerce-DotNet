using AutoMapper;
using Product.Application.Dtos;
using Product.Application.DTOs;
using Product.Domain.Interfaces;
using ProductEntity = Product.Domain.Entities.Product;

namespace Product.Application.UseCases
{
    public class CreateProduct
    {
        private readonly IProductRepository _repository;
        private readonly IMapper _mapper;

        public CreateProduct(
            IProductRepository repository,
            IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<ProductDto> ExecuteAsync(ProductRequestDto request)
        {
            var product = _mapper.Map<ProductEntity>(request);

            var createdProduct = await _repository.CreateAsync(product);

            return _mapper.Map<ProductDto>(createdProduct);
        }
    }
}