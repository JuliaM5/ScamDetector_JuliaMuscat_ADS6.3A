
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ScamChecker_JuliaMuscat_ADS6._3A.Repositories;
using System.Security.Claims;

namespace ScamChecker_JuliaMuscat_ADS6._3A.Controllers
{
    [Authorize]
    public class HistoryController : Controller
    {
        IScreenshotCheckRepository screenshotCheckRepository;
        public HistoryController(IScreenshotCheckRepository screenshotCheckRepository)
        {
            this.screenshotCheckRepository = screenshotCheckRepository;
        }
        public IActionResult List()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;    // the signed-in user
            var checks = screenshotCheckRepository.GetAll(userId);
            return View(checks);
        }
        public IActionResult Details(Guid id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var check = screenshotCheckRepository.Get(id, userId);
            if(check == null)
            {
                return NotFound();
            }
            return View(check);
        }
    }
}
