using Microsoft.EntityFrameworkCore;
using ScamDetector_JuliaMuscat_ADS6._3A.Models.Domain;

namespace ScamDetector_JuliaMuscat_ADS6._3A.Data
{
    public class ScamCheckDbContext : DbContext
    {
        public ScamCheckDbContext(DbContextOptions options) : base(options)
        { }

        public DbSet<ScreenshotCheck> ScreenshotChecks { get; set; }

    }

}