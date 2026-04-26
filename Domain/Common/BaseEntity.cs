using System.ComponentModel.DataAnnotations.Schema;
using System.Security.Cryptography;

namespace Domain.Common
{
    public abstract class BaseEntity<T> : IEntity<T>
    {
        public T Id { get; protected set; }
		[NotMapped]
		private readonly List<DomainEvent> _domainEvents = new();
		[NotMapped]
		public IReadOnlyCollection<DomainEvent> DomainEvents => _domainEvents;

		protected void AddDomainEvent(DomainEvent eventItem)
		{
			_domainEvents.Add(eventItem);
		}

		public void ClearDomainEvents()
		{
			_domainEvents.Clear();
		}
	}
	//public abstract class BaseEntity<TId>
	//{
	//	public TId Id { get; protected set; }

	//	private readonly List<DomainEvent> _domainEvents = new();

	//	public IReadOnlyCollection<DomainEvent> DomainEvents => _domainEvents;

	//	protected void AddDomainEvent(DomainEvent eventItem)
	//	{
	//		_domainEvents.Add(eventItem);
	//	}

	//	public void ClearDomainEvents()
	//	{
	//		_domainEvents.Clear();
	//	}
	//}
}
