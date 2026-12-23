using Microsoft.AspNetCore.Mvc;
using ScamDetector_JuliaMuscat_ADS6._3A.Models.Domain;
using ScamDetector_JuliaMuscat_ADS6._3A.Repositories;
using System.Net;

namespace ScamDetector_JuliaMuscat_ADS6._3A.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AnalyseController : ControllerBase
    {
        IImageRepository imageRepository;
        IScreenshotCheckRepository screenshotCheckRepository;
        public AnalyseController(IImageRepository imageRepository, IScreenshotCheckRepository screenshotCheckRepository)
        {
            this.imageRepository = imageRepository;
            this.screenshotCheckRepository = screenshotCheckRepository;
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
            var uploadResult = imageRepository.Upload(file);
            if (uploadResult == null)
                return Problem("Something went wrong!", null, (int)HttpStatusCode.InternalServerError);

            // 3. Create the record
            var screenshotCheck = new ScreenshotCheck
            {
                UserId = "test-user",              // replaced when login is added
                CreatedAt = DateTime.Now,
                ImagePublicId = uploadResult.PublicId,
                ImageUrl = uploadResult.SecureUrl.ToString(),
                Verdict = "Pending",               // replaced by the AI later
                Feedback = "No feedback yet"       // replaced by the AI later
            };

            // 4. Save it and send it back
            screenshotCheck = screenshotCheckRepository.Add(screenshotCheck);
            return Ok(screenshotCheck);
        }
    }
}