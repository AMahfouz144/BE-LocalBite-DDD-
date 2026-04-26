using Microsoft.AspNetCore.Http;

namespace Application.Abstractions.Infrastructure
{
	public interface IImageService
	{
		Task<string> UploadAsync(IFormFile file);
	}
}
