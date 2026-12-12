using AutoMapper;
using Product.Application.Dtos;
using Product.Application.DTOs;
using ProductEntity = Product.Domain.Entities.Product;

namespace Product.Application.Mapping
{
    public class ProductMapping : Profile
    {
        public ProductMapping()
        {
            CreateMap<ProductEntity, ProductDto>();

            CreateMap<ProductRequestDto, ProductEntity>();
        }
    }
}