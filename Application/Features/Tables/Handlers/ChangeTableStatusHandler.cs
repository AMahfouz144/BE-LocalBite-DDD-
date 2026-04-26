using Application.Abstractions;
using Application.Common.Results;
using Application.Features.Tables.Commands;
using Domain;
using MediatR;

namespace Application.Features.Tables.Handlers
{
	public class ChangeTableStatusHandler: IRequestHandler<ChangeTableStatusCommand, Result>
	{
		private readonly IGenericRepository<Table> _repo;
		private readonly IUnitOfWork _uow;

		public ChangeTableStatusHandler(IGenericRepository<Table> repo,IUnitOfWork uow)
		{
			_repo = repo;
			_uow = uow;
		}

		public async Task<Result> Handle(ChangeTableStatusCommand request,CancellationToken cancellationToken)
		{
			var table = await _repo.GetByIdAsync(request.TableId);

			if (table is null)
				return Result.Failure("Table not found");

			table.ChangeStatus(request.Status);

			await _uow.SaveChangesAsync(cancellationToken);

			return Result.Success();
		}
	}
}
