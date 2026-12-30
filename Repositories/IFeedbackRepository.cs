namespace ScamChecker_JuliaMuscat_ADS6._3A.Repositories
{
    public interface IFeedbackRepository
    {
        // Returns null when the AI is unavailable
        (string Verdict, string Feedback)? Analyse(IFormFile file);
    }
}
