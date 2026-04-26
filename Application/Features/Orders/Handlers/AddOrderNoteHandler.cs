using Application.Abstractions;
using Application.Common.Results;
using MediatR;

namespace Application.Features.Orders.Handlers
{
	public class AddOrderNoteHandler : IRequestHandler<AddOrderNoteCommand,Result>
	{
		private readonly IOrderRepository _orderRepository;
		private readonly IUnitOfWork _unitOfWork;

		public AddOrderNoteHandler(
			IOrderRepository orderRepository,
			IUnitOfWork unitOfWork)
		{
			_orderRepository = orderRepository;
			_unitOfWork = unitOfWork;
		}

		public async Task<Result> Handle(AddOrderNoteCommand request, CancellationToken cancellationToken)
		{
			var order = await _orderRepository.GetByIdAsync(request.OrderId, cancellationToken);

			if (order is null)
				return Result.Failure("Order not found");

			order.AddNote(request.Note);

			await _unitOfWork.SaveChangesAsync(cancellationToken);

			return Result.Success();
		}
	}
}
