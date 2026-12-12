using AutoMapper;
using Order.Application.DTOs;
using Order.Application.Services;
using Order.Domain.Interfaces;
using Order.Domain.Entities;
using OrderEntity = Order.Domain.Aggregates.Order;

namespace Order.Application.UseCases
{
    public class CreateOrder
    {
        private readonly IOrderRepository _repository;
        private readonly ICustomerService _customerService;
        private readonly IProductService _productService;
        private readonly IMapper _mapper;

        public CreateOrder(
            IOrderRepository repository,
            ICustomerService customerService,
            IProductService productService,
            IMapper mapper)
        {
            _repository = repository;
            _customerService = customerService;
            _productService = productService;
            _mapper = mapper;
        }

        public async Task<OrderDto?> ExecuteAsync(CreateOrderRequestDto request)
        {
            var customer = await _customerService
                .GetCustomerByIdAsync(request.CustomerId);

            if (customer == null)
                return null;

            var order = new OrderEntity
            {
                Fecha = DateTime.Now,
                CustomerId = customer.Id,
                CustomerName = customer.Nombre,
                Items = new List<OrderItem>()
            };

            decimal total = 0;

            foreach (var itemRequest in request.Items)
            {
                var product = await _productService
                    .GetProductByIdAsync(itemRequest.ProductId);

                if (product == null)
                    continue;

                var quantity = itemRequest.Quantity;

                if (quantity > product.Stock)
                    quantity = product.Stock;

                if (quantity <= 0)
                    continue;

                var subtotal = product.Precio * quantity;

                var orderItem = new OrderItem
                {
                    ProductId = product.Id,
                    ProductName = product.Nombre,
                    UnitPrice = product.Precio,
                    Quantity = quantity,
                    Subtotal = subtotal
                };

                order.Items.Add(orderItem);

                total += subtotal;

                var productRequest = new ProductRequestDto
                {
                    Nombre = product.Nombre,
                    Descripcion = product.Descripcion,
                    Precio = product.Precio,
                    Stock = product.Stock - quantity
                };

                await _productService.UpdateProductAsync(
                    product.Id,
                    productRequest);
            }

            order.Total = total;

            if (order.Items.Count == 0)
                return null;

            var createdOrder = await _repository.CreateAsync(order);

            return _mapper.Map<OrderDto>(createdOrder);
        }
    }
}