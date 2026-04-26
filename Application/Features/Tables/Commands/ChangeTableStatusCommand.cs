
using Application.Common.Results;
using Domain.Enums;
using MediatR;

namespace Application.Features.Tables.Commands
{
	public record ChangeTableStatusCommand(Guid TableId,TableStatus Status) : IRequest<Result>;
}
