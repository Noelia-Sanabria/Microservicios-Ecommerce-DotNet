using AutoMapper;
using Product.Application.Dtos;
using Product.Domain.Interfaces;

namespace Product.Application.UseCases
{
    public class GetProducts
    {
        private readonly IProductRepository _repository;
        private readonly IMapper _mapper;

        public GetProducts(
            IProductRepository repository,
            IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<List<ProductDto>> ExecuteAsync()
        {
            var allProducts = await _repository.GetAsync();

            var products = allProducts
                .Where(p => !p.IsDeleted)
                .ToList();

            return _mapper.Map<List<ProductDto>>(products);
        }
    }
}