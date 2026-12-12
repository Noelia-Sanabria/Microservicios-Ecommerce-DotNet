using System.Net;
using System.Net.Http.Json;
using Order.Application.DTOs;
using Order.Application.Services;

namespace Order.Infrastructure.ExternalServices
{
    public class CustomerService : ICustomerService
    {
        private readonly HttpClient _httpClient;

        public CustomerService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<CustomerDto?> GetCustomerByIdAsync(int id)
        {
            var response = await _httpClient.GetAsync($"api/Customer/{id}");

            if (response.StatusCode == HttpStatusCode.NotFound)
                return null;

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<CustomerDto>();
        }
    }
}