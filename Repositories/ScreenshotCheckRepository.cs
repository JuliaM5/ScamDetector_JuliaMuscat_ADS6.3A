using ScamDetector_JuliaMuscat_ADS6._3A.Data;
using ScamDetector_JuliaMuscat_ADS6._3A.Models.Domain;

namespace ScamDetector_JuliaMuscat_ADS6._3A.Repositories
{
    public class ScreenshotCheckRepository : IScreenshotCheckRepository
    {
        ScamCheckDbContext scamCheckDbContext;
        public ScreenshotCheckRepository(ScamCheckDbContext scamCheckDbContext)
        {
            this.scamCheckDbContext = scamCheckDbContext;
        }
        public ScreenshotCheck Add(ScreenshotCheck screenshot)
        {
            scamCheckDbContext.ScreenshotChecks.Add(screenshot);
            scamCheckDbContext.SaveChanges();
            return screenshot;
        }

        public IEnumerable<ScreenshotCheck> GetAll(string userId)
        {
            return scamCheckDbContext.ScreenshotChecks
                .Where(s => s.UserId == userId)
                .OrderByDescending(s => s.CreatedAt)
                .ToList();
        }

        public ScreenshotCheck? Get(Guid id, string userId)
        {
            return scamCheckDbContext.ScreenshotChecks.FirstOrDefault(s => s.Id == id && s.UserId == userId);
        }

    }
}
