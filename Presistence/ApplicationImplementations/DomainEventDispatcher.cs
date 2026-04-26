using Application.Common.Interfaces;
using Domain.Common;
using MediatR;

namespace Persistence.ApplicationImplementations
{
	public class DomainEventDispatcher : IDomainEventDispatcher
	{
		private readonly IMediator _mediator;

		public DomainEventDispatcher(IMediator mediator)
		{
			_mediator = mediator;
		}

		public async Task DispatchAsync(IEnumerable<DomainEvent> events)
		{
			foreach (var domainEvent in events)
			{
				await _mediator.Publish(domainEvent);
			}
		}
	}
}
