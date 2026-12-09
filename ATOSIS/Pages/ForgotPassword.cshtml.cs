using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Proje.Pages
{
    public class ForgotPasswordModel : PageModel
    {
        [BindProperty]
        public string Email { get; set; }

        public string ErrorMessage { get; set; }
        public bool IsSuccess { get; set; }

        public void OnGet()
        {
            IsSuccess = false;
        }

        public IActionResult OnPost()
        {
            if (string.IsNullOrEmpty(Email))
            {
                ErrorMessage = "Lütfen e-posta adresinizi girin.";
                return Page();
            }

            if (!Email.Contains("@"))
            {
                ErrorMessage = "Geçerli bir e-posta adresi girin.";
                return Page();
            }

            IsSuccess = true;
            return Page();
        }
    }
}