using Application.Abstractions;
using Application.Common.Results;
using MediatR;


namespace Application.Features.Orders.Handlers
{
	public class CompleteOrderHandler : IRequestHandler<CompleteOrderCommand, Result>
	{
		private readonly IOrderRepository _orderRepository;
		private readonly IUnitOfWork _unitOfWork;

		public CompleteOrderHandler(
			IOrderRepository orderRepository,
			IUnitOfWork unitOfWork)
		{
			_orderRepository = orderRepository;
			_unitOfWork = unitOfWork;
		}

		public async Task<Result> Handle(CompleteOrderCommand request, CancellationToken cancellationToken)
		{
			var order = await _orderRepository.GetByIdAsync(request.OrderId, cancellationToken);

			if (order is null)
				return Result.Failure("Order not found");

			order.Complete();

			await _unitOfWork.SaveChangesAsync(cancellationToken);

			return Result.Success();
		}
	}
}
