using Application.Common.Results;
using MediatR;

namespace Application.Features.Orders
{
	public record AddOrderNoteCommand(Guid OrderId,string Note) : IRequest<Result>;
}
