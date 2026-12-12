using System.Net;
using System.Net.Http.Json;
using Order.Application.DTOs;
using Order.Application.Services;

namespace Order.Infrastructure.ExternalServices
{
    public class ProductService : IProductService
    {
        private readonly HttpClient _httpClient;

        public ProductService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<ProductDto?> GetProductByIdAsync(int id)
        {
            var response = await _httpClient.GetAsync($"api/Product/{id}");

            if (response.StatusCode == HttpStatusCode.NotFound)
                return null;

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<ProductDto>();
        }

        public async Task<bool> UpdateProductAsync(
            int id,
            ProductRequestDto product)
        {
            var response = await _httpClient.PutAsJsonAsync(
                $"api/Product/{id}",
                product);

            return response.IsSuccessStatusCode;
        }
    }
}