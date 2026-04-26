using Application.Common.Results;
using MediatR;


namespace Application.Features.Tables
{
	public record CreateTableCommand(string Name,int Capacity) : IRequest<Result<Guid>>;
}
