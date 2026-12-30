using System.ComponentModel.DataAnnotations;

namespace ScamChecker_JuliaMuscat_ADS6._3A.Models.ViewModels
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Please enter your username.")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter your password.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        // The page the user wanted before being sent to sign in
        public string? ReturnUrl { get; set; }
    }
}
