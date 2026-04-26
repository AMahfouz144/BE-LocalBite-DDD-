using Application.Common.Results;
using FluentValidation;
using MediatR;


namespace Application.Common.Behaviors
{
	public class ValidationBehavior<TRequest, TResponse>: IPipelineBehavior<TRequest, TResponse>
	{
		private readonly IEnumerable<IValidator<TRequest>> _validators;

		public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
		{
			_validators = validators;
		}

		public async Task<TResponse> Handle(TRequest request,CancellationToken cancellationToken,RequestHandlerDelegate<TResponse> next)
		{
			if (!_validators.Any())
				return await next();

			var context = new ValidationContext<TRequest>(request);

			var validationResults = await Task.WhenAll(
				_validators.Select(v => v.ValidateAsync(context, cancellationToken))
			);

			var failures = validationResults
				.SelectMany(r => r.Errors)
				.Where(f => f != null)
				.ToList();

			if (failures.Any())
			{
				var errorMessages = failures
					.Select(f => f.ErrorMessage)
					.ToList();

				var error = string.Join(" | ", errorMessages);

				if (typeof(TResponse) == typeof(Result))
					return (TResponse)(object)Result.Failure(error);

				if (typeof(TResponse).IsGenericType &&
					typeof(TResponse).GetGenericTypeDefinition() == typeof(Result<>))
				{
					var resultType = typeof(TResponse).GenericTypeArguments[0];

					var failureMethod = typeof(Result<>)
						.MakeGenericType(resultType)
						.GetMethod("Failure");

					return (TResponse)failureMethod!
						.Invoke(null, new object[] { error })!;
				}
			}

			return await next();
		}
	}
}
