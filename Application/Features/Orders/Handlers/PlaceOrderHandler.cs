using Application.Abstractions;
using Application.Common.Results;
using Domain;
using Domain.Enums;
using MediatR;

namespace Application.Features.Orders.Handlers
{
	public class PlaceOrderHandler
		: IRequestHandler<PlaceOrderCommand, Result<Guid>>
	{
		private readonly IGenericRepository<Order> _orderRepo;
		private readonly IGenericRepository<Product> _productRepo;
		private readonly IUnitOfWork _unitOfWork;

		public PlaceOrderHandler(IGenericRepository<Order> orderRepo,IGenericRepository<Product> productRepo,IUnitOfWork unitOfWork)
		{
			_orderRepo = orderRepo;
			_productRepo = productRepo;
			_unitOfWork = unitOfWork;
		}

		public async Task<Result<Guid>> Handle(PlaceOrderCommand request,CancellationToken cancellationToken)
		{
			var req = request.Request;

			// 🔥 1. Validate items
			if (req.Items == null || !req.Items.Any())
				return Result<Guid>.Failure("Order must have items");

			// 🔥 2. Create Order
			var order = new Order(
				req.CustomerId,
				req.GuestUserId,
				req.DeliveryType);

			// 🔥 3. Set Address
			if (req.DeliveryType == DeliveryType.Delivery)
				order.SetAddress(req.Address!);

			// 🔥 4. Add Note
			if (!string.IsNullOrWhiteSpace(req.Notes))
				order.AddNote(req.Notes);

			// 🔥 5. Load products 
			var productIds = req.Items.Select(x => x.ProductId).ToList();

			var products = await _productRepo
				.FindAsync(p => productIds.Contains(p.Id), cancellationToken);

			var productDict = products.ToDictionary(p => p.Id);

			// 🔥 6. Add Items
			foreach (var item in req.Items)
			{
				if (!productDict.TryGetValue(item.ProductId, out var product))
					return Result<Guid>.Failure($"Product {item.ProductId} not found");

				order.AddItem(
					product.Id,
					product.Price,
					item.Quantity);
			}

			// 🔥 7. Complete Order
			order.Complete();

			// 🔥 8. Save
			await _orderRepo.AddAsync(order, cancellationToken);
			await _unitOfWork.SaveChangesAsync(cancellationToken);

			return Result<Guid>.Success(order.Id);
		}
	}
}
