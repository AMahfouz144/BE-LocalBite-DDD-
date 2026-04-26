using Application.Common;
using Application.Common.Results;
using Application.Features.Orders.DTOs;
using MediatR;

namespace Application.Features.Orders
{

	public record GetOrdersQuery(
		int PageNumber = 1,
		int PageSize = 10,
		string? Status = null
	) : IRequest<Result<PaginatedResult<OrderListDto>>>;
}
