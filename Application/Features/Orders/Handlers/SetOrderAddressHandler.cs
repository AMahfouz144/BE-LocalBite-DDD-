using Application.Abstractions;
using Application.Common.Results;
using MediatR;


namespace Application.Features.Orders
{
	public class SetOrderAddressHandler : IRequestHandler<SetOrderAddressCommand,Result>
	{
		private readonly IOrderRepository _orderRepository;
		private readonly IUnitOfWork _unitOfWork;

		public SetOrderAddressHandler(
			IOrderRepository orderRepository,
			IUnitOfWork unitOfWork)
		{
			_orderRepository = orderRepository;
			_unitOfWork = unitOfWork;
		}

		public async Task<Result> Handle(SetOrderAddressCommand request, CancellationToken cancellationToken)
		{
			var order = await _orderRepository.GetByIdAsync(request.OrderId, cancellationToken);

			if (order is null)
				return Result.Failure("Order not found");

			// Domain Logic
			order.SetAddress(request.Address);

			await _unitOfWork.SaveChangesAsync(cancellationToken);

			return Result.Success();
		}
	}
}
