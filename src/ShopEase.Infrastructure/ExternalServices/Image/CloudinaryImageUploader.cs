using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using Microsoft.Extensions.Options;
using ShopEase.Application.Interfaces;
using ShopEase.Infrastructure.ExternalServices.Image.Settings;

namespace ShopEase.Infrastructure.ExternalServices.Image
{
    public class CloudinaryImageUploader : IImageUploader
    {

        private readonly Cloudinary _cloudinary;

        public CloudinaryImageUploader(IOptions<CloudinarySettings> config)
        {
            var account = new Account(
                config.Value.CloudName,
                config.Value.APIKey,
                config.Value.APISecret
            );
            _cloudinary = new Cloudinary(account);
        }

        public async Task<string> UploadAsync(Stream fileStream, string fileName)
        {
            var uploadParams = new ImageUploadParams
            {
                File = new FileDescription(fileName, fileStream),
                UseFilename = true,
                UniqueFilename = false,
                Overwrite = false
            };

            var uploadResult = await _cloudinary.UploadAsync(uploadParams);
            return uploadResult.SecureUrl.ToString();
        }
    }
}

