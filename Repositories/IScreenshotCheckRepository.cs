using ScamDetector_JuliaMuscat_ADS6._3A.Models.Domain;

namespace ScamDetector_JuliaMuscat_ADS6._3A.Repositories
{
    public interface IScreenshotCheckRepository
    {
        IEnumerable<ScreenshotCheck> GetAll(string userId);
        ScreenshotCheck Add(ScreenshotCheck screenshotCheck);

        ScreenshotCheck? Get(Guid id, string userId);

    }

}
