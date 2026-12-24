using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using Task.Interfaces;

namespace Task.Implementations
{
    public class ImageService : IImageService
    {
        private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".webp" };

        private readonly IConfiguration _config;

        public ImageService(IConfiguration config)
        {
            _config = config;
        }

        public bool IsValidImage(IFormFile image)
        {
            var extension = Path.GetExtension(image.FileName).ToLowerInvariant();

            return AllowedExtensions.Contains(extension);
        }

        public async Task<string> UploadImage(IFormFile image)
        {
            var cloudName = _config["Cloudinary:CloudName"] ??
                throw new InvalidOperationException("Cloudinary CloudName Missed");

            var apiKey = _config["Cloudinary:ApiKey"] ??
                throw new InvalidOperationException("Cloudinary ApiKey Missed");

            var apiSecret = _config["Cloudinary:ApiSecret"] ??
                throw new InvalidOperationException("Cloudinary ApiSecret Missed");

            var cloudinary = new Cloudinary(new Account(cloudName, apiKey, apiSecret));

            using var stream = image.OpenReadStream();

            var result = await cloudinary.UploadAsync(new ImageUploadParams
            {
                File = new FileDescription(image.FileName, stream)
            });

            if (result.Error is not null)
                throw new InvalidOperationException($"Image upload failed: {result.Error.Message}");

            return result.SecureUrl.ToString();
        }
    }
}
