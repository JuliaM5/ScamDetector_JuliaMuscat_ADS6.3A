using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ScamChecker_JuliaMuscat_ADS6._3A.Models.Domain;

namespace ScamChecker_JuliaMuscat_ADS6._3A.Data
{
    public class ScamCheckDbContext : IdentityDbContext
    {
        public ScamCheckDbContext(DbContextOptions options) : base(options)
        { }

        public DbSet<ScreenshotCheck> ScreenshotChecks { get; set; }

    }

}