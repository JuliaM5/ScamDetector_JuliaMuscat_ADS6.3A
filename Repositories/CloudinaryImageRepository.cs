using CloudinaryDotNet;
using CloudinaryDotNet.Actions;

namespace ScamChecker_JuliaMuscat_ADS6._3A.Repositories
{
    public class CloudinaryImageRepository:IImageRepository
    {
        IConfiguration configuration;
        Account account;

        public CloudinaryImageRepository(IConfiguration configuration)
        {
            this.configuration = configuration;
            account = new Account(
                configuration.GetSection("Cloudinary")["CloudName"],
                configuration.GetSection("Cloudinary")["ApiKey"],
                configuration.GetSection("Cloudinary")["ApiSecret"]);
        }

        public ImageUploadResult? Upload(IFormFile file)
        {
            var client = new Cloudinary(account);
            var uploadParams = new ImageUploadParams()
            {
                File = new FileDescription(file.FileName, file.OpenReadStream()),
                DisplayName = file.FileName
            };

            try
            {
                var uploadResult = client.Upload(uploadParams);
                if (uploadResult != null && uploadResult.StatusCode == System.Net.HttpStatusCode.OK)
                    return uploadResult;
                else
                    return null;
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}

