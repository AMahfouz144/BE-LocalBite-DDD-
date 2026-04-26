using Domain.Common;

namespace Application.Common.Interfaces
{
	public interface IDomainEventDispatcher
	{
		Task DispatchAsync(IEnumerable<DomainEvent> events);
	}
}
