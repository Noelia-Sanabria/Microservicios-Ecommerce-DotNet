using AutoMapper;
using Product.Application.Dtos;
using Product.Domain.Interfaces;

namespace Product.Application.UseCases
{
    public class GetProductById
    {
        private readonly IProductRepository _repository;
        private readonly IMapper _mapper;

        public GetProductById(
            IProductRepository repository,
            IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<ProductDto?> ExecuteAsync(int id)
        {
            var product = await _repository.GetByIdAsync(id);

            if (product == null || product.IsDeleted)
            {
                return null;
            }

            return _mapper.Map<ProductDto>(product);
        }
    }
}