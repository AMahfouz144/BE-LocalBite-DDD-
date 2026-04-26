using Application.Abstractions;
using Application.Common.Results;
using Application.Features.Orders;
using Domain;
using MediatR;

public class CreateOrderHandler : IRequestHandler<CreateOrderCommand, Result<Guid>>
{
	private readonly IOrderRepository _orderRepository;
	private readonly IUnitOfWork _unitOfWork;

	public CreateOrderHandler(
		IOrderRepository orderRepository,
		IUnitOfWork unitOfWork)
	{
		_orderRepository = orderRepository;
		_unitOfWork = unitOfWork;
	}

	public async Task<Result<Guid>> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
	{
		var order = new Order(
			request.CustomerId,
			request.GuestUserId,
			request.DeliveryType
		);

		await _orderRepository.AddAsync(order, cancellationToken);

		await _unitOfWork.SaveChangesAsync(cancellationToken);

		return Result<Guid>.Success(order.Id);
	}
}