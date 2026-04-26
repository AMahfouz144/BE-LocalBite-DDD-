using MediatR;
using Application.Common.Results;
namespace Application.Common.Behaviors
{
	public class ExceptionHandlingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
	{
		public async Task<TResponse> Handle(TRequest request, CancellationToken cancellationToken,RequestHandlerDelegate<TResponse> next)
		{
			try
			{
				return await next();
			}
			catch (Exception ex)
			{
				// ⚠️ مهم: لازم TResponse يكون Result أو Result<T>

				if (typeof(TResponse) == typeof(Result))
				{
					return (TResponse)(object)Result.Failure(ex.Message);
				}

				if (typeof(TResponse).IsGenericType &&
					typeof(TResponse).GetGenericTypeDefinition() == typeof(Result<>))
				{
					var resultType = typeof(TResponse).GenericTypeArguments[0];

					var failureMethod = typeof(Result<>)
						.MakeGenericType(resultType)
						.GetMethod("Failure");

					return (TResponse)failureMethod!
						.Invoke(null, new object[] { ex.Message })!;
				}

				throw;
			}
		}
	}
}
