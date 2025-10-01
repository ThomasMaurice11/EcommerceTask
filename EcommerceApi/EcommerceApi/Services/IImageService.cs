namespace EcommerceApi.Services
{
    public interface IImageService
    {
        Task<string?> SaveImageAsync(IFormFile imageFile, string productCode);
        Task<bool> DeleteImageAsync(string imagePath);
        string GetImageUrl(string imagePath);
    }
}
