using CloudinaryDotNet.Actions;

namespace ScamDetector_JuliaMuscat_ADS6._3A.Repositories
{
    public interface IImageRepository
    {
        public ImageUploadResult? Upload(IFormFile file);
    }
}
