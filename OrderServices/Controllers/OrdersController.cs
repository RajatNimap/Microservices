using Microsoft.AspNetCore.Mvc;
using OrderServices.Commands;
using OrderServices.Queries;
using SharedKernel.Abstractions;
using SharedKernel.Orders;

namespace OrderServices.Controllers;

[ApiController]
[Route("orders/cqrs")]
public sealed class OrdersController(
    ICommandDispatcher commandDispatcher,
    IQueryDispatcher queryDispatcher) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<OrderDto>> CreateOrder(
        CreateOrderRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var order = await commandDispatcher.SendAsync(
                new CreateOrderCommand(
                    request.ProductId,
                    request.ProductName,
                    request.Quantity,
                    request.UnitPrice,
                    request.CustomerEmail),
                cancellationToken);

            return CreatedAtAction(nameof(GetById), new { id = order.Id }, order);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { ex.Message });
        }
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyCollection<OrderDto>>> GetAll(CancellationToken cancellationToken)
    {
        var orders = await queryDispatcher.SendAsync(new GetOrdersQuery(), cancellationToken);
        return Ok(orders);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<OrderDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var order = await queryDispatcher.SendAsync(new GetOrderByIdQuery(id), cancellationToken);

        return order is null
            ? NotFound()
            : Ok(order);
    }
}

