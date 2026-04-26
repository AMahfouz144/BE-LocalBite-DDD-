using Application.Common.Results;
using Application.Features.Products.DTOs;
using MediatR;

namespace Application.Features.Products.Queries
{
	public record GetTopSellingProductsQuery(int Top = 5): IRequest<Result<List<TopProductDto>>>;
}
