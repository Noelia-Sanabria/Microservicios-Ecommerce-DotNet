using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Product.Application.DTOs;
using Product.Application.UseCases;

namespace Product.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly GetProducts _getProducts;
        private readonly GetProductById _getProductById;
        private readonly CreateProduct _createProduct;
        private readonly UpdateProduct _updateProduct;
        private readonly DeleteProduct _deleteProduct;
        private readonly IValidator<ProductRequestDto> _validator;

        public ProductController(
            GetProducts getProducts,
            GetProductById getProductById,
            CreateProduct createProduct,
            UpdateProduct updateProduct,
            DeleteProduct deleteProduct,
            IValidator<ProductRequestDto> validator)
        {
            _getProducts = getProducts;
            _getProductById = getProductById;
            _createProduct = createProduct;
            _updateProduct = updateProduct;
            _deleteProduct = deleteProduct;
            _validator = validator;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var products = await _getProducts.ExecuteAsync();

            return Ok(products);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var product = await _getProductById.ExecuteAsync(id);

            if (product == null)
            {
                return NotFound();
            }

            return Ok(product);
        }

        [HttpPost]
        public async Task<IActionResult> Create(ProductRequestDto request)
        {
            var validationResult = await _validator.ValidateAsync(request);

            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors);
            }

            var product = await _createProduct.ExecuteAsync(request);

            return CreatedAtAction(
                nameof(GetById),
                new { id = product.Id },
                product);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(
            int id,
            ProductRequestDto request)
        {
            var validationResult = await _validator.ValidateAsync(request);

            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors);
            }

            var product = await _updateProduct.ExecuteAsync(id, request);

            if (product == null)
            {
                return NotFound();
            }

            return Ok(product);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _deleteProduct.ExecuteAsync(id);

            if (!deleted)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}