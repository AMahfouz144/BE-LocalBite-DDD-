using Application.Abstractions;
using Application.Common.Results;
using Domain;
using MediatR;

namespace Application.Features.Tables
{
	public class CreateTableHandler
		: IRequestHandler<CreateTableCommand, Result<Guid>>
	{
		private readonly IGenericRepository<Table> _repo;
		private readonly IUnitOfWork _uow;

		public CreateTableHandler(IGenericRepository<Table> repo, IUnitOfWork uow)
		{
			_repo = repo;
			_uow = uow;
		}

		public async Task<Result<Guid>> Handle(CreateTableCommand request,CancellationToken cancellationToken)
		{
			var table = new Table(request.Name, request.Capacity);

			await _repo.AddAsync(table, cancellationToken);
			await _uow.SaveChangesAsync(cancellationToken);

			return Result<Guid>.Success(table.Id);
		}
	}
}
