using Application.Abstractions;
using Application.Common.Results;
using Application.Features.Products.Commands;
using MediatR;
using Domain;

namespace Application.Features.Products.Handlers
{
	public class ChangeProductPriceHandler: IRequestHandler<ChangeProductPriceCommand, Result>
	{
		private readonly IGenericRepository<Product> _repo;
		private readonly IUnitOfWork _unitOfWork;

		public ChangeProductPriceHandler(IGenericRepository<Product> repo,IUnitOfWork unitOfWork)
		{
			_repo = repo;
			_unitOfWork = unitOfWork;
		}

		public async Task<Result> Handle(ChangeProductPriceCommand request,CancellationToken cancellationToken)
		{
			var product = await _repo.GetByIdAsync(request.ProductId);

			if (product is null)
				return Result.Failure("Product not found");

			product.UpdatePrice(request.NewPrice);

			await _unitOfWork.SaveChangesAsync(cancellationToken);

			return Result.Success();
		}
	}
}
