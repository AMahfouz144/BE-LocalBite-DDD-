using Application.Abstractions.Infrastructure;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
namespace Infrastructre.Services.Image
{
	public class LocalImageService : IImageService
	{
		private readonly string _rootPath;

		public LocalImageService(IConfiguration config)
		{
			_rootPath = config["Storage:ImagesPath"]
						?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images");
		}

		public async Task<string> UploadAsync(IFormFile file)
		{
			if (!Directory.Exists(_rootPath))
				Directory.CreateDirectory(_rootPath);

			var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";

			var filePath = Path.Combine(_rootPath, fileName);

			using var stream = new FileStream(filePath, FileMode.Create);
			await file.CopyToAsync(stream);

			return $"/images/{fileName}";
		}
	}
}
