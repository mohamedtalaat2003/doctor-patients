namespace Task.Interfaces
{
    public interface IImageService
    {
        bool IsValidImage(IFormFile image);
        Task<string> UploadImage(IFormFile image);
    }
}
