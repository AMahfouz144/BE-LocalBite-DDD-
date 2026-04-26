using Application.Abstractions;
using Application.Common.Results;
using MediatR;

namespace Application.Features.Orders.Handlers
{
	public class AddItemToOrderHandler : IRequestHandler<AddItemToOrderCommand,Result>
	{
		private readonly IOrderRepository _orderRepository;
		private readonly IProductRepository _productRepository;
		private readonly IUnitOfWork _unitOfWork;

		public AddItemToOrderHandler(
			IOrderRepository orderRepository,
			IProductRepository productRepository,
			IUnitOfWork unitOfWork)
		{
			_orderRepository = orderRepository;
			_productRepository = productRepository;
			_unitOfWork = unitOfWork;
		}

		public async Task<Result> Handle(AddItemToOrderCommand request, CancellationToken cancellationToken)
		{
			// 1. Get Order
			var order = await _orderRepository.GetByIdAsync(request.OrderId, cancellationToken);

			if (order is null)
				return Result.Failure("Order not found");

			// 2. Get Product
			var product = await _productRepository.GetByIdAsync(request.ProductId, cancellationToken);

			if (product is null)
				return Result.Failure("Product not found");

			// 3. Business Logic (Domain)
			order.AddItem(product.Id, product.Price, request.Quantity);

			// 4. Save
			await _unitOfWork.SaveChangesAsync(cancellationToken);

			return Result.Success();
		}
	}
}
