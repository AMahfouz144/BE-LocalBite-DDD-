using Domain.Common;
using Domain.Enums;

namespace Domain
{
	public class Table : BaseEntity<Guid>
	{
		public string Name { get; private set; }
		public int Capacity { get; private set; }
		public TableStatus Status { get; private set; }

		private readonly List<Guid> _activeReservations = new();

		private Table() { }

		public Table(string name, int capacity)
		{
			if (string.IsNullOrWhiteSpace(name))
				throw new Exception("Table name is required");

			if (capacity <= 0)
				throw new Exception("Invalid capacity");

			Name = name;
			Capacity = capacity;
			Status = TableStatus.Available;
		}
		public void Reserve(Guid reservationId)
		{
			if (Status == TableStatus.Disabled)
				throw new Exception("Table is disabled");

			if (Status == TableStatus.Occupied)
				throw new Exception("Table is currently occupied");

			if (_activeReservations.Contains(reservationId))
				throw new Exception("Reservation already assigned");

			Status = TableStatus.Reserved;
			_activeReservations.Add(reservationId);
		}

		public void Free(Guid reservationId)
		{
			if (!_activeReservations.Contains(reservationId))
				throw new Exception("Reservation not found for this table");

			_activeReservations.Remove(reservationId);

			if (_activeReservations.Count == 0)
				Status = TableStatus.Available;
		}
		public void Occupy()
		{
			if (Status != TableStatus.Reserved)
				throw new Exception("Table must be reserved first");

			Status = TableStatus.Occupied;
		}
		public void UpdateCapacity(int capacity)
		{
			if (capacity <= 0)
				throw new Exception("Invalid capacity");

			Capacity = capacity;
		}
		public void ChangeStatus(TableStatus status)
		{
			Status = status;
		}
	}
}
