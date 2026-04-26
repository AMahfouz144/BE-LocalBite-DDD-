

using Application.Abstractions;
using Application.Common.Results;
using Domain;
using MediatR;

namespace Application.Features.Categories
{
	public class CreateCategoryHandler
	: IRequestHandler<CreateCategoryCommand, Result<Guid>>
	{
		private readonly IGenericRepository<Category> _repo;
		private readonly IUnitOfWork _unitOfWork;

		public CreateCategoryHandler(IGenericRepository<Category> repo,IUnitOfWork unitOfWork)
		{
			_repo = repo;
			_unitOfWork = unitOfWork;
		}

		public async Task<Result<Guid>> Handle(	CreateCategoryCommand request,CancellationToken cancellationToken)
		{
			var category = new Category(request.Name);

			await _repo.AddAsync(category, cancellationToken);

			await _unitOfWork.SaveChangesAsync(cancellationToken);

			return Result<Guid>.Success(category.Id);
		}
	}
}
