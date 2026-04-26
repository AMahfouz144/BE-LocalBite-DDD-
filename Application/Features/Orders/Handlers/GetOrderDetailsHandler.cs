using Application.Common.Interfaces;
using Application.Common.Results;
	using Application.Features.Orders.Queries;
	using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Orders
	{
		public class GetOrderDetailsHandler: IRequestHandler<GetOrderDetailsQuery, Result<OrderDetailsDto>>
		{
			private readonly IAppDbContext _context;

			public GetOrderDetailsHandler(IAppDbContext context)
			{
				_context = context;
			}

			public async Task<Result<OrderDetailsDto>> Handle(
				GetOrderDetailsQuery request,
				CancellationToken cancellationToken)
			{
				var order = await _context.Orders
					.Where(o => o.Id == request.OrderId)
					.Select(o => new OrderDetailsDto
					{
						Id = o.Id,
						TotalPrice = o.Items.Sum(i => i.Price * i.Quantity),
						Status = o.OrderStatus.ToString(),
						DeliveryType = o.DeliveryType.ToString(),

						Items = o.Items.Select(i => new OrderItemDto
						{
							ProductId = i.ProductId,
							Quantity = i.Quantity,
							Price = i.Price
						}).ToList()
					})
					.FirstOrDefaultAsync(cancellationToken);

				if (order is null)
					return Result<OrderDetailsDto>.Failure("Order not found");

				return Result<OrderDetailsDto>.Success(order);
			}
		}
	}
