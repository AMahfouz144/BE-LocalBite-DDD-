using Application.Abstractions;
using Application.Common.Results;
using Application.Features.Products.Commands;
using MediatR;
using Domain;

namespace Application.Features.Products.Handlers
{
	public class UpdateProductHandler: IRequestHandler<UpdateProductCommand, Result>
	{
		private readonly IGenericRepository<Product> _repo;
		private readonly IUnitOfWork _unitOfWork;

		public UpdateProductHandler(IGenericRepository<Product> repo,IUnitOfWork unitOfWork)
		{
			_repo = repo;
			_unitOfWork = unitOfWork;
		}

		public async Task<Result> Handle(UpdateProductCommand request,CancellationToken cancellationToken)
		{
			var product = await _repo.GetByIdAsync(request.Id);

			if (product is null)
				return Result.Failure("Product not found");

			product.UpdateDetails(request.Name, request.Description);

			await _unitOfWork.SaveChangesAsync(cancellationToken);

			return Result.Success();
		}
	}
}
