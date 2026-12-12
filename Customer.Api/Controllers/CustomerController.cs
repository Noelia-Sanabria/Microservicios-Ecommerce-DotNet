using Customer.Application.DTOs;
using Customer.Application.UseCases;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace Customer.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomerController : ControllerBase
    {
        private readonly GetCustomers _getCustomers;
        private readonly GetCustomerById _getCustomerById;
        private readonly CreateCustomer _createCustomer;
        private readonly UpdateCustomer _updateCustomer;
        private readonly DeleteCustomer _deleteCustomer;
        private readonly IValidator<CustomerRequestDto> _validator;

        public CustomerController(
            GetCustomers getCustomers,
            GetCustomerById getCustomerById,
            CreateCustomer createCustomer,
            UpdateCustomer updateCustomer,
            DeleteCustomer deleteCustomer,
            IValidator<CustomerRequestDto> validator)
        {
            _getCustomers = getCustomers;
            _getCustomerById = getCustomerById;
            _createCustomer = createCustomer;
            _updateCustomer = updateCustomer;
            _deleteCustomer = deleteCustomer;
            _validator = validator;
        }

        [HttpGet]
        public async Task<ActionResult<List<CustomerDto>>> Get()
        {
            var customers = await _getCustomers.ExecuteAsync();

            return Ok(customers);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CustomerDto>> GetById(int id)
        {
            var customer = await _getCustomerById.ExecuteAsync(id);

            if (customer == null)
                return NotFound();

            return Ok(customer);
        }

        [HttpPost]
        public async Task<ActionResult<CustomerDto>> Create(
            CustomerRequestDto request)
        {
            var validationResult = await _validator.ValidateAsync(request);

            if (!validationResult.IsValid)
                return BadRequest(validationResult.Errors);

            var customer = await _createCustomer.ExecuteAsync(request);

            return CreatedAtAction(
                nameof(GetById),
                new { id = customer.Id },
                customer);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<CustomerDto>> Update(
            int id,
            CustomerRequestDto request)
        {
            var validationResult = await _validator.ValidateAsync(request);

            if (!validationResult.IsValid)
                return BadRequest(validationResult.Errors);

            var customer = await _updateCustomer.ExecuteAsync(id, request);

            if (customer == null)
                return NotFound();

            return Ok(customer);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _deleteCustomer.ExecuteAsync(id);

            if (!deleted)
                return NotFound();

            return NoContent();
        }
    }
}