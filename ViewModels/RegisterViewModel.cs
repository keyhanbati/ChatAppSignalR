using System.ComponentModel.DataAnnotations;

namespace ChatApp.ViewModels
{
    public class RegisterViewModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "رمز عبور با تأیید آن مطابقت ندارد.")]
        public string ConfirmPassword { get; set; }

        
        [Required]
        public string Username { get; set; }

    }
}

