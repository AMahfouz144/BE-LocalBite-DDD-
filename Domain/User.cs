using Domain.Common;
using Domain.Enums;
namespace Domain
{
	public class User : AuditableEntity<Guid>
	{
		public string FullName { get; private set; }
		public string HashPassword { get; private set; }
		public string Email { get; private set; }
		public string Phone { get; private set; }

		public UserRole UserRole { get; private set; }
		public bool IsActive { get; private set; }
		//public void ChangePassword(string newPasswordHash){

		//}
		private User() { }

		public User(string fullName, string email, string phone, string passwordHash)
		{
			if (string.IsNullOrWhiteSpace(fullName))
				throw new Exception("Full name is required");

			if (string.IsNullOrWhiteSpace(email))
				throw new Exception("Email is required");
			FullName = fullName;
			Email = email;
			Phone = phone;
			HashPassword = passwordHash;
			IsActive = true;
		}

		public void Deactivate()
		{
			IsActive = false;
		}
	}
}