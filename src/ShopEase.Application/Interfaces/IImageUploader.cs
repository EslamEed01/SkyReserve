namespace ShopEase.Application.Interfaces
{
    public interface IImageUploader
    {
        Task<string> UploadAsync(Stream fileStream, string fileName);
    }
}
