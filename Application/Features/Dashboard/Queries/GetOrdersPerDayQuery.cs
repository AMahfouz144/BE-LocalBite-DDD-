using Application.Common.Results;
using Application.Features.Dashboard.DTOs;
using MediatR;

namespace Application.Features.Dashboard.Queries
{
	public record GetOrdersPerDayQuery(DateTime From,DateTime To) : IRequest<Result<List<OrdersPerDayDto>>>;
}
