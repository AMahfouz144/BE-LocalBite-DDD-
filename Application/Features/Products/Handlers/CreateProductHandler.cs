
using Application.Abstractions;
using Application.Abstractions.Infrastructure;
using Application.Common.Results;
using Application.Features.Products.Commands;
using Domain;
using MediatR;

namespace Application.Features.Products.Handlers
{
	public class CreateProductHandler
	: IRequestHandler<CreateProductCommand, Result<Guid>>
	{
		private readonly IGenericRepository<Product> _productRepo;
		private readonly IGenericRepository<Category> _categoryRepo;
		private readonly IImageService _imageService;
		private readonly IUnitOfWork _unitOfWork;

		public CreateProductHandler(
			IGenericRepository<Product> productRepo,
			IGenericRepository<Category> categoryRepo,
			IImageService imageService,
			IUnitOfWork unitOfWork)
		{
			_productRepo = productRepo;
			_categoryRepo = categoryRepo;
			_unitOfWork = unitOfWork;
			_imageService = imageService;
		}

		public async Task<Result<Guid>> Handle(CreateProductCommand request,CancellationToken cancellationToken)
		{
			// Ensure the category exists
			var categoryExists = await _categoryRepo.AnyAsync(x => x.Id == request.Request.CategoryId, cancellationToken);

			if (!categoryExists)
				return Result<Guid>.Failure("Category not found");

			string? imageUrl = null;

			if (request.Request.Image != null)
			{
				imageUrl = await _imageService.UploadAsync(request.Request.Image);
			}

			// Create the product
			var product = new Product(request.Request.Name,request.Request.Description,request.Request.Price,request.Request.CategoryId);
		
			if (imageUrl != null)
				product.SetImage(imageUrl);

			await _productRepo.AddAsync(product, cancellationToken);

			await _unitOfWork.SaveChangesAsync(cancellationToken);

			return Result<Guid>.Success(product.Id);
		}
	}
}
