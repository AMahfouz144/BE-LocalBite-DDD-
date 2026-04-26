using Application.Common.Results;
using Application.Features.Products.DTOs;
using MediatR;

namespace Application.Features.Products.Commands
{
	public record CreateProductCommand(CreateProductRequest Request) : IRequest<Result<Guid>>;
}
