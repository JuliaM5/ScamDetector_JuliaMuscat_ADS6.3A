using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ScamChecker_JuliaMuscat_ADS6._3A.Models.Domain;
using ScamChecker_JuliaMuscat_ADS6._3A.Repositories;
using System.Security.Claims;

namespace ScamChecker_JuliaMuscat_ADS6._3A.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class AnalyseController : ControllerBase
    {
        IImageRepository imageRepository;
        IScreenshotCheckRepository screenshotCheckRepository;
        IFeedbackRepository feedbackRepository;
        public AnalyseController(IImageRepository imageRepository, IScreenshotCheckRepository screenshotCheckRepository, IFeedbackRepository feedbackRepository)
        {
            this.imageRepository = imageRepository;
            this.screenshotCheckRepository = screenshotCheckRepository;
            this.feedbackRepository = feedbackRepository;
        }

        [HttpPost]
        public IActionResult Upload(IFormFile? file)
        {

            // 1. File validation before uploading
           
            if (file == null || file.Length == 0)
                return BadRequest(new { error = "Please choose an image to upload." });

            if (file.Length > 5 * 1024 * 1024)
                return BadRequest(new { error = "The image must be smaller than 5 MB." });

            var extension = Path.GetExtension(file.FileName).ToLower();
            if (extension != ".jpg" && extension != ".jpeg" && extension != ".png")
                return BadRequest(new { error = "Only JPG and PNG images are allowed." });


            // 2. Upload the image to Cloudinary
            var aiResult = feedbackRepository.Analyse(file);
            if (aiResult == null)
                return StatusCode(503, new { error = "The AI is unavailable. Please try again later." });

            var uploadResult = imageRepository.Upload(file);
            if (uploadResult == null)
                return StatusCode(503, new { error = "Cloudinary is unavailable. Please try again later." });
            // 3. Create the record
            var screenshotCheck = new ScreenshotCheck
            {
                UserId = User.FindFirstValue(ClaimTypes.NameIdentifier)!,    // the signed-in user
                CreatedAt = DateTime.Now,
                ImagePublicId = uploadResult.PublicId,
                ImageUrl = uploadResult.SecureUrl.ToString(),
                Verdict = aiResult.Value.Verdict,               
                Feedback = aiResult.Value.Feedback     
            };

            // 4. Save it and send it back
            screenshotCheck = screenshotCheckRepository.Add(screenshotCheck);
            return Ok(screenshotCheck);
        }
    }
}