using Application.Common;
using Application.Common.Results;
using Application.Features.Products.DTOs;
using MediatR;
namespace Application.Features.Products.Queries
{
	public record GetProductsQuery(
		string? Search,
		Guid? CategoryId,
		int Page = 1,
		int PageSize = 10
	) : IRequest<Result<PagedResult<ProductDto>>>;
}
