using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Order.Application.DTOs;
using Order.Application.UseCases;

namespace Order.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderController : ControllerBase
    {
        private readonly GetOrders _getOrders;
        private readonly GetOrderById _getOrderById;
        private readonly CreateOrder _createOrder;
        private readonly IValidator<CreateOrderRequestDto> _validator;

        public OrderController(
            GetOrders getOrders,
            GetOrderById getOrderById,
            CreateOrder createOrder,
            IValidator<CreateOrderRequestDto> validator)
        {
            _getOrders = getOrders;
            _getOrderById = getOrderById;
            _createOrder = createOrder;
            _validator = validator;
        }

        [HttpGet]
        public async Task<ActionResult<List<OrderDto>>> Get()
        {
            var orders = await _getOrders.ExecuteAsync();

            return Ok(orders);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<OrderDto>> GetById(int id)
        {
            var order = await _getOrderById.ExecuteAsync(id);

            if (order == null)
                return NotFound();

            return Ok(order);
        }

        [HttpPost]
        public async Task<ActionResult<OrderDto>> Create(
            CreateOrderRequestDto request)
        {
            var validationResult = await _validator.ValidateAsync(request);

            if (!validationResult.IsValid)
                return BadRequest(validationResult.Errors);

            var order = await _createOrder.ExecuteAsync(request);

            if (order == null)
                return NotFound();

            return CreatedAtAction(
                nameof(GetById),
                new { id = order.Id },
                order);
        }
    }
}