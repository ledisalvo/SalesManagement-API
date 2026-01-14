using MediatR;
using Microsoft.AspNetCore.Mvc;
using SalesManagement.Application.Features.Customer.CreateCustomer;
using SalesManagement.Application.Features.Customer.GetCustomerById;
using SalesManagement.Application.Features.Orders.GetCustomerOrders;

namespace SalesManagement.Api.Controllers
{
    [ApiController]
    [Route("api/customers")]
    public class CustomersController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CustomersController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateCustomerCommand command)
        {
            var id = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetById), new { id }, null);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _mediator.Send(
                new GetCustomerByIdQuery(id));

            return Ok(result);
        }
    }

}
