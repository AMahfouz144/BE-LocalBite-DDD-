namespace Application.Common.Results
{
	public static class Errors
	{
		public static class Order
		{
			public const string Empty = "Order is empty";
			public const string AlreadyCompleted = "Order already completed";
		}

		public static class Product
		{
			public const string InvalidPrice = "Invalid price";
		}
	}
}
