using EShop.Application.Customers.Commands.CreateCustomer;
using EShop.Application.Customers.Commands.DeleteCustomer;
using EShop.Application.Customers.Commands.UpdateCustomer;
using EShop.Application.Customers.Queries.GetCustomerById;
using EShop.Application.Customers.Queries.GetCustomers;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EShop.WebApi.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class CustomersController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CustomersController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [Authorize(Roles = "admin,customer")]
        [HttpPost]
        public async Task<IActionResult> CreateAsync(CreateCustomerCommand request)
        {
            var customerId = await _mediator.Send(request);
            return Ok(customerId);
        }

        [Authorize(Roles ="admin")]
        [HttpPut]
        public async Task<IActionResult> UpdateAsync(UpdateCustomerCommand request)
        {
            var customer = await _mediator.Send(request);
            return NoContent();
        }

        [Authorize(Roles = "admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAsync(Guid id)
        {
            await _mediator.Send(new DeleteCustomerCommand { Id = id });
            return NoContent();
        }

        [Authorize(Roles = "admin")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetByIdAsync(Guid id)
        {
            var customer = await _mediator.Send(new GetCustomerByIdQuery { Id = id });
            if (customer == null)
                return NotFound();

            return Ok(customer);
        }

        [Authorize(Roles = "admin")]
        [HttpGet]
        public async Task<IActionResult> GetAllAsync()
        {
            var customers = await _mediator.Send(new GetCustomersQuery());
            return Ok(customers);
        }

    }
}
