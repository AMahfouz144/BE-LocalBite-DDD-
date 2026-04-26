
using Application.Common.Results;
using MediatR;

namespace Application.Features.Tables.Commands
{
	public record UpdateTableCapacityCommand(Guid TableId,int Capacity) : IRequest<Result>;
}
