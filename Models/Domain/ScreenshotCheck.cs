
namespace ScamDetector_JuliaMuscat_ADS6._3A.Models.Domain
{
    public class ScreenshotCheck
    {
        public Guid Id { get; set; }
        public string UserId { get; set; }
        public DateTime CreatedAt { get; set; }
        public string ImagePublicId { get; set; } //Cloudinary ID

        public string ImageUrl { get; set; }
        public string Verdict { get; set; } //Scam or not 
        public string Feedback { get; set; }  // AI feedback
    }

}
