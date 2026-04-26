	using Domain.Common;

	namespace Domain
	{
	public class UserGuest : AuditableEntity<Guid>
	{
		public string? Name { get; private set; }
		public string? Phone { get; private set; }
		public string? Email { get; private set; }

		private UserGuest() { }

		public UserGuest(string name, string phone, string email)
		{
			Name = name;
			Phone = phone;
			Email = email;
		}
	}
}