

using Application.Features.Orders;
using Application.Features.Orders.DTOs;
using Application.Features.Orders.Queries;
using BE_LocalBite.Common;
using MediatR;
using Microsoft.AspNetCore.Mvc;
namespace BE_LocalBite.Controllers
{
	[ApiController]
	[Route("api/orders")]
	public class OrdersController : ControllerBase
	{
		private readonly IMediator _mediator;

		public OrdersController(IMediator mediator)
		{
			_mediator = mediator;
		}

		[HttpPost]
		public async Task<IActionResult> Create(CreateOrderCommand command)
		{
			var result = await _mediator.Send(command);

			return result.ToActionResult();
		}

		[HttpPost("{id}/items")]
		public async Task<IActionResult> AddItem(Guid id, AddItemToOrderCommand command)
		{
			var updatedCommand = command with { OrderId = id };

			var result = await _mediator.Send(updatedCommand);

			return result.ToActionResult();
		}

		[HttpPost("{id}/address")]
		public async Task<IActionResult> SetAddress(Guid id, SetOrderAddressCommand command)
		{
			var updatedCommand = command with { OrderId = id };

			var result = await _mediator.Send(updatedCommand);

			return result.ToActionResult();
		}

		
		//AddOrderNote
		//setOrderAddress
		//AddItemToOrder
				
		[HttpPost("{id}/note")]
		public async Task<IActionResult> AddNote(Guid id, AddOrderNoteCommand command)
		{
			var updatedCommand = command with { OrderId = id };

			var result = await _mediator.Send(updatedCommand);

			return result.ToActionResult();
		}

		[HttpPost("{id}/complete")]
		public async Task<IActionResult> Complete(Guid id)
		{
			var command = new CompleteOrderCommand(id);

			var result = await _mediator.Send(command);

			return result.ToActionResult();
		}
		[HttpGet("{id}")]
		public async Task<IActionResult> Get(Guid id)
		{
			var result = await _mediator.Send(new GetOrderDetailsQuery(id));

			return result.ToActionResult();
		}
		[HttpGet]
		public async Task<IActionResult> GetAll([FromQuery] GetOrdersQuery query)
		{
			var result = await _mediator.Send(query);

			return result.ToActionResult();
		}
		[HttpPost("place")]
		public async Task<IActionResult> PlaceOrder(PlaceOrderRequest request)
		{
			var result = await _mediator.Send(new PlaceOrderCommand(request));

			return result.ToActionResult();
		}
	}
}
